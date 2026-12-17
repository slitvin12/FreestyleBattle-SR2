using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using MelonLoader;

namespace FreestyleBattle
{
    public static class MicCapture
    {
        public const int SampleRate = 16000;
        public const int Channels = 1;
        public const int BitsPerSample = 16;
        private const int ChunkMs = 40;
        private const int ChunkSamples = SampleRate * ChunkMs / 1000; // 640
        private const int ChunkBytes = ChunkSamples * 2; // 1280
        private const int BufferCount = 8;

        private const int WAVE_FORMAT_PCM = 1;
        private const uint CALLBACK_EVENT = 0x00050000;
        private const uint WHDR_DONE = 0x00000001;
        private const uint WAVE_MAPPER = unchecked((uint)-1);
        private const int MaxTurnRecordingBytes = SampleRate * 2 * 180; // ~3 min cap

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WAVEINCAPSW
        {
            public ushort wMid;
            public ushort wPid;
            public uint vDriverVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string szPname;
            public uint dwFormats;
            public ushort wChannels;
            public ushort wReserved1;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WAVEFORMATEX
        {
            public ushort wFormatTag;
            public ushort nChannels;
            public uint nSamplesPerSec;
            public uint nAvgBytesPerSec;
            public ushort nBlockAlign;
            public ushort wBitsPerSample;
            public ushort cbSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WAVEHDR
        {
            public IntPtr lpData;
            public uint dwBufferLength;
            public uint dwBytesRecorded;
            public IntPtr dwUser;
            public uint dwFlags;
            public uint dwLoops;
            public IntPtr lpNext;
            public IntPtr reserved;
        }

        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern uint waveInGetNumDevs();

        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern uint waveInGetDevCapsW(UIntPtr uDeviceID, out WAVEINCAPSW pwic, uint cbwic);

        [DllImport("winmm.dll")]
        private static extern uint waveInOpen(out IntPtr phwi, uint uDeviceID, ref WAVEFORMATEX pwfx, IntPtr dwCallback, IntPtr dwInstance, uint fdwOpen);

        [DllImport("winmm.dll")]
        private static extern uint waveInPrepareHeader(IntPtr hwi, IntPtr pwh, uint cbwh);

        [DllImport("winmm.dll")]
        private static extern uint waveInUnprepareHeader(IntPtr hwi, IntPtr pwh, uint cbwh);

        [DllImport("winmm.dll")]
        private static extern uint waveInAddBuffer(IntPtr hwi, IntPtr pwh, uint cbwh);

        [DllImport("winmm.dll")]
        private static extern uint waveInStart(IntPtr hwi);

        [DllImport("winmm.dll")]
        private static extern uint waveInStop(IntPtr hwi);

        [DllImport("winmm.dll")]
        private static extern uint waveInReset(IntPtr hwi);

        [DllImport("winmm.dll")]
        private static extern uint waveInClose(IntPtr hwi);

        private static readonly object DeviceLock = new object();
        private static readonly object LockObj = new object();
        private static IntPtr _hWaveIn = IntPtr.Zero;
        private static AutoResetEvent _waveEvent;
        private static Thread _readerThread;
        private static volatile bool _running;
        private static volatile bool _stopping;

        private static byte[][] _pcmBuffers;
        private static GCHandle[] _pcmPins;
        private static IntPtr[] _hdrPtrs;

        private static readonly Queue<byte[]> PendingChunks = new Queue<byte[]>();
        private static readonly MemoryStream TurnRecording = new MemoryStream(16000 * 2 * 30);
        private static volatile bool _recordTurn;

        private static float _noiseFloor = 0.012f;
        private static float _prevRms = 0f;
        private static long _lastOnsetTicks;

        public static volatile float Level;
        public static volatile bool IsVoiced;
        public static volatile bool OnsetFlag;
        public static volatile float VoicedSeconds;
        public static string LastError { get; private set; } = "";
        public static bool IsOpen => _running && _hWaveIn != IntPtr.Zero;

        public static List<string> ListDevices()
        {
            var list = new List<string>();
            try
            {
                uint count = waveInGetNumDevs();
                uint cb = (uint)Marshal.SizeOf<WAVEINCAPSW>();
                for (uint i = 0; i < count; i++)
                {
                    if (waveInGetDevCapsW((UIntPtr)i, out var caps, cb) == 0 && !string.IsNullOrWhiteSpace(caps.szPname))
                        list.Add(caps.szPname.Trim());
                }
            }
            catch (Exception e)
            {
                LastError = e.Message;
            }
            return list;
        }

        public static bool Open(string deviceName)
        {
            lock (DeviceLock)
            {
                CloseInternal();
                LastError = "";

                uint devId = WAVE_MAPPER;
                if (!string.IsNullOrWhiteSpace(deviceName))
                {
                    var devs = ListDevices();
                    for (int i = 0; i < devs.Count; i++)
                    {
                        if (string.Equals(devs[i], deviceName, StringComparison.OrdinalIgnoreCase))
                        {
                            devId = (uint)i;
                            break;
                        }
                    }
                }

                var fmt = new WAVEFORMATEX
                {
                    wFormatTag = WAVE_FORMAT_PCM,
                    nChannels = Channels,
                    nSamplesPerSec = SampleRate,
                    wBitsPerSample = BitsPerSample,
                    nBlockAlign = Channels * BitsPerSample / 8,
                    nAvgBytesPerSec = SampleRate * Channels * BitsPerSample / 8,
                    cbSize = 0
                };

                _waveEvent = new AutoResetEvent(false);
                IntPtr evtHandle = _waveEvent.SafeWaitHandle.DangerousGetHandle();
                uint res = waveInOpen(out _hWaveIn, devId, ref fmt, evtHandle, IntPtr.Zero, CALLBACK_EVENT);
                if (res != 0 || _hWaveIn == IntPtr.Zero)
                {
                    LastError = $"waveInOpen failed (code {res})";
                    _hWaveIn = IntPtr.Zero;
                    CloseInternal();
                    return false;
                }

                try
                {
                    _pcmBuffers = new byte[BufferCount][];
                    _pcmPins = new GCHandle[BufferCount];
                    _hdrPtrs = new IntPtr[BufferCount];
                    uint hdrSize = (uint)Marshal.SizeOf<WAVEHDR>();

                    for (int i = 0; i < BufferCount; i++)
                    {
                        _pcmBuffers[i] = new byte[ChunkBytes];
                        _pcmPins[i] = GCHandle.Alloc(_pcmBuffers[i], GCHandleType.Pinned);
                        var hdr = new WAVEHDR
                        {
                            lpData = _pcmPins[i].AddrOfPinnedObject(),
                            dwBufferLength = (uint)ChunkBytes,
                            dwUser = (IntPtr)i
                        };
                        _hdrPtrs[i] = Marshal.AllocHGlobal((int)hdrSize);
                        Marshal.StructureToPtr(hdr, _hdrPtrs[i], false);
                        uint prep = waveInPrepareHeader(_hWaveIn, _hdrPtrs[i], hdrSize);
                        if (prep != 0) throw new InvalidOperationException($"waveInPrepareHeader failed (code {prep})");
                        uint add = waveInAddBuffer(_hWaveIn, _hdrPtrs[i], hdrSize);
                        if (add != 0) throw new InvalidOperationException($"waveInAddBuffer failed (code {add})");
                    }

                    _stopping = false;
                    _running = true;
                    res = waveInStart(_hWaveIn);
                    if (res != 0)
                    {
                        LastError = $"waveInStart failed (code {res})";
                        CloseInternal();
                        return false;
                    }

                    _readerThread = new Thread(ReaderLoop)
                    {
                        IsBackground = true,
                        Name = "FreestyleMicReader"
                    };
                    _readerThread.Start();
                    return true;
                }
                catch (Exception e)
                {
                    LastError = e.Message;
                    CloseInternal();
                    return false;
                }
            }
        }

        public static void Close()
        {
            lock (DeviceLock)
            {
                CloseInternal();
            }
        }

        private static void CloseInternal()
        {
            _stopping = true;
            _running = false;
            IntPtr h = _hWaveIn;
            _hWaveIn = IntPtr.Zero;

            if (h != IntPtr.Zero)
            {
                try { waveInStop(h); } catch { }
                try { waveInReset(h); } catch { }
            }

            try { _waveEvent?.Set(); } catch { }

            if (_readerThread != null)
            {
                try
                {
                    if (_readerThread.IsAlive && _readerThread != Thread.CurrentThread)
                        _readerThread.Join(1000);
                }
                catch { }
                _readerThread = null;
            }

            if (h != IntPtr.Zero)
            {
                uint hdrSize = (uint)Marshal.SizeOf<WAVEHDR>();
                if (_hdrPtrs != null)
                {
                    for (int i = 0; i < _hdrPtrs.Length; i++)
                    {
                        if (_hdrPtrs[i] != IntPtr.Zero)
                        {
                            try { waveInUnprepareHeader(h, _hdrPtrs[i], hdrSize); } catch { }
                            try { Marshal.FreeHGlobal(_hdrPtrs[i]); } catch { }
                            _hdrPtrs[i] = IntPtr.Zero;
                        }
                    }
                }
                try { waveInClose(h); } catch { }
            }
            else if (_hdrPtrs != null)
            {
                for (int i = 0; i < _hdrPtrs.Length; i++)
                {
                    if (_hdrPtrs[i] != IntPtr.Zero)
                    {
                        try { Marshal.FreeHGlobal(_hdrPtrs[i]); } catch { }
                        _hdrPtrs[i] = IntPtr.Zero;
                    }
                }
            }

            if (_pcmPins != null)
            {
                for (int i = 0; i < _pcmPins.Length; i++)
                {
                    if (_pcmPins[i].IsAllocated) _pcmPins[i].Free();
                }
            }
            if (_waveEvent != null)
            {
                try { _waveEvent.Dispose(); } catch { }
                _waveEvent = null;
            }
            _pcmBuffers = null;
            _pcmPins = null;
            _hdrPtrs = null;
            Level = 0f;
            IsVoiced = false;
        }

        public static void BeginTurnRecording()
        {
            lock (LockObj)
            {
                PendingChunks.Clear();
                TurnRecording.SetLength(0);
                VoicedSeconds = 0f;
                _recordTurn = true;
            }
        }

        public static void EndTurnRecording()
        {
            lock (LockObj)
            {
                _recordTurn = false;
            }
        }

        public static byte[] DequeueChunk()
        {
            lock (LockObj)
            {
                return PendingChunks.Count > 0 ? PendingChunks.Dequeue() : null;
            }
        }

        public static bool ConsumeOnset()
        {
            if (!OnsetFlag) return false;
            OnsetFlag = false;
            return true;
        }

        public static byte[] BuildWavBytes()
        {
            byte[] pcm;
            lock (LockObj)
            {
                pcm = TurnRecording.ToArray();
            }
            using var ms = new MemoryStream(44 + pcm.Length);
            using var bw = new BinaryWriter(ms, Encoding.ASCII);
            bw.Write(Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36 + pcm.Length);
            bw.Write(Encoding.ASCII.GetBytes("WAVE"));
            bw.Write(Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)Channels);
            bw.Write(SampleRate);
            bw.Write(SampleRate * Channels * BitsPerSample / 8);
            bw.Write((short)(Channels * BitsPerSample / 8));
            bw.Write((short)BitsPerSample);
            bw.Write(Encoding.ASCII.GetBytes("data"));
            bw.Write(pcm.Length);
            bw.Write(pcm);
            return ms.ToArray();
        }

        private static void ReaderLoop()
        {
            uint hdrSize = (uint)Marshal.SizeOf<WAVEHDR>();
            while (!_stopping && _running)
            {
                try
                {
                    var ev = _waveEvent;
                    if (ev == null) break;
                    ev.WaitOne(80);
                    if (_stopping || !_running) break;

                    IntPtr h = _hWaveIn;
                    var hdrs = _hdrPtrs;
                    var bufs = _pcmBuffers;
                    if (h == IntPtr.Zero || hdrs == null || bufs == null) break;

                    for (int i = 0; i < hdrs.Length; i++)
                    {
                        if (_stopping || !_running) break;
                        IntPtr hp = hdrs[i];
                        if (hp == IntPtr.Zero) continue;

                        var hdr = Marshal.PtrToStructure<WAVEHDR>(hp);
                        if ((hdr.dwFlags & WHDR_DONE) == 0) continue;

                        int recorded = (int)Math.Min(hdr.dwBytesRecorded, (uint)bufs[i].Length);
                        if (recorded > 0)
                        {
                            byte[] copy = new byte[recorded];
                            Buffer.BlockCopy(bufs[i], 0, copy, 0, recorded);
                            ProcessPcm(copy);
                        }

                        if (!_stopping && _running && _hWaveIn != IntPtr.Zero)
                        {
                            waveInAddBuffer(h, hp, hdrSize);
                        }
                    }
                }
                catch { }
            }
        }

        private static void ProcessPcm(byte[] pcm)
        {
            int samples = pcm.Length / 2;
            if (samples == 0) return;

            double sumSq = 0;
            for (int i = 0; i < samples; i++)
            {
                short s = (short)(pcm[i * 2] | (pcm[i * 2 + 1] << 8));
                float f = s / 32768f;
                sumSq += f * f;
            }
            float rms = (float)Math.Sqrt(sumSq / samples);
            Level = Level * 0.45f + Math.Clamp(rms * 4.5f, 0f, 1f) * 0.55f;

            if (rms < _noiseFloor * 1.4f)
                _noiseFloor = _noiseFloor * 0.96f + Math.Clamp(rms, 0.004f, 0.04f) * 0.04f;

            float voiceThreshold = Math.Max(0.022f, _noiseFloor * 2.6f);
            bool voiced = rms >= voiceThreshold;
            IsVoiced = voiced;

            // Sharp attack onset detection for "та!" calibration
            long nowTicks = DateTime.UtcNow.Ticks;
            if (rms > Math.Max(0.045f, _prevRms * 2.2f) && (nowTicks - _lastOnsetTicks) > TimeSpan.TicksPerMillisecond * 160)
            {
                _lastOnsetTicks = nowTicks;
                OnsetFlag = true;
            }
            _prevRms = rms;

            lock (LockObj)
            {
                if (_recordTurn && TurnRecording.Length + pcm.Length <= MaxTurnRecordingBytes)
                {
                    TurnRecording.Write(pcm, 0, pcm.Length);
                    if (voiced) VoicedSeconds += (float)samples / SampleRate;
                }
                if (PendingChunks.Count < 60)
                    PendingChunks.Enqueue(pcm);
            }
        }
    }
}
