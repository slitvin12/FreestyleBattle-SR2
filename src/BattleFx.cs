using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FreestyleBattle
{
    public static class BattleFx
    {
        private static bool _hooksBound;
        private static float _baseFov = -1f;
        private static float _fovBoost;
        private static float _shakeStart;
        private static float _shakeEnd;
        private static float _shakeAmp;
        private static Vector3 _lastShakeOffset;

        private static float _bounceVel;
        private static float _bounceY;
        private static float _squash; // > 0 = stretched tall, < 0 = squashed wide
        private static float _squashVel;

        private static GameObject _scaledMobGo;
        private static Vector3 _savedMobScale = Vector3.one;
        private static GameObject _fxRoot;
        private static readonly List<Material> KeptMaterials = new List<Material>();
        private static Material _matGlowParticle;
        private static Material _matSnowParticle;

        public static Vector3 CurrentSlimeBounceOffset => new Vector3(0f, _bounceY, 0f);

        private static void EnsureHooks()
        {
            if (_hooksBound) return;
            _hooksBound = true;
            SlimeRap.OnSyllableBeat += HandleSyllableBeat;
        }

        private static void HandleSyllableBeat(bool stressed)
        {
            var s = BattleManager.Active;
            if (s == null || s.Phase != BattlePhase.MobTurn) return;

            if (stressed)
            {
                if (_bounceY <= 0.14f) _bounceVel = Mathf.Max(_bounceVel, 2.35f);
                _squashVel += 3.6f;
                if (s.MobGo != null)
                    SlimeBubbles.PulseTarget(s.MobGo.transform);
            }
            else
            {
                if (_bounceY <= 0.08f) _bounceVel = Mathf.Max(_bounceVel, 1.35f);
                _squashVel += 1.9f;
            }
        }

        public static void Reset()
        {
            EnsureHooks();
            RestoreMobScale();
            if (_baseFov > 10f && Camera.main != null)
            {
                try { Camera.main.fieldOfView = _baseFov; } catch { }
            }
            _baseFov = -1f;
            _fovBoost = 0f;
            _shakeEnd = 0f;
            _shakeAmp = 0f;
            _lastShakeOffset = Vector3.zero;
            _bounceY = 0f;
            _bounceVel = 0f;
            _squash = 0f;
            _squashVel = 0f;
        }

        public static void OnBeatPulse(bool strongBeat)
        {
            EnsureHooks();
            if (!Cfg.Current.ColdFx) return;
            _fovBoost = strongBeat ? -2.3f : -0.9f;
            if (strongBeat)
            {
                if (_bounceY <= 0.08f) _bounceVel = Mathf.Max(_bounceVel, 2.75f);
                _squashVel += 3.2f;
            }
            else
            {
                _squashVel += 1.1f;
            }
        }

        public static void TriggerShake(float durationSec, float amp)
        {
            float now = Time.unscaledTime;
            float dur = Mathf.Max(0.08f, durationSec);
            if (now >= _shakeEnd)
            {
                _shakeStart = now;
                _shakeEnd = now + dur;
                _shakeAmp = amp;
            }
            else
            {
                _shakeEnd = Math.Max(_shakeEnd, now + dur);
                _shakeAmp = Math.Max(_shakeAmp, amp);
            }
        }

        public static void TriggerResultFx(BattleSession s)
        {
            EnsureHooks();
            if (s == null || !Cfg.Current.ColdFx) return;
            bool isGordo = s.Plan.IsGordo;
            Vector3 center = s.MobGo != null
                ? s.MobGo.transform.position + Vector3.up * (isGordo ? 2.1f : 0.85f)
                : (Camera.main != null ? Camera.main.transform.position + Camera.main.transform.forward * 3.5f : Vector3.zero);
            if (center == Vector3.zero) return;

            bool isBoss = s.Plan.TierLevel >= 5 || s.Plan.IsTarr || s.Plan.IsGordo;

            if (s.FinalOutcome == "WIN")
            {
                if (s.IsAbsoluteZero)
                {
                    TriggerShake(0.75f, 0.36f);
                    // Shatter blast of icy cyan shards
                    SpawnBurst(center, new Color(0.65f, 0.96f, 1.00f, 1f), Color.white, 85, 6.2f, 0.24f, 1.35f, 0.28f, false);
                    // Swirling snowflake blizzard around opponent
                    SpawnBurst(center + Vector3.up * 0.6f, new Color(0.78f, 0.96f, 1.00f, 1f), Color.white, 65, 3.0f, 0.34f, 2.4f, 0.06f, true);
                    if (Camera.main != null)
                        SpawnBurst(Camera.main.transform.position + Camera.main.transform.forward * 2.5f + Vector3.up * 0.9f, new Color(0.80f, 0.97f, 1.00f, 1f), Color.white, 36, 2.2f, 0.28f, 2.0f, 0.08f, true);
                }
                else if (s.IsColdFinale)
                {
                    TriggerShake(0.48f, 0.24f);
                    SpawnBurst(center, new Color(0.55f, 0.93f, 1.00f, 1f), Color.white, 55, 4.6f, 0.22f, 1.25f, 0.25f, false);
                    SpawnBurst(center + Vector3.up * 0.5f, new Color(0.80f, 0.97f, 1.00f, 1f), Color.white, 38, 2.4f, 0.30f, 2.0f, 0.08f, true);
                }
                else
                {
                    TriggerShake(0.28f, 0.14f);
                    SpawnBurst(center, new Color(0.32f, 0.96f, 0.62f, 1f), new Color(0.65f, 1.00f, 0.85f, 1f), 40, 3.8f, 0.22f, 1.15f, 0.30f, false);
                }

                // Golden fireworks burst on Boss (Tier 5 Tarr/Gordo) victory!
                if (isBoss)
                {
                    TriggerShake(0.65f, 0.32f);
                    SpawnBurst(center + Vector3.up * 0.4f, new Color(1.00f, 0.84f, 0.24f, 1f), new Color(1.00f, 0.96f, 0.72f, 1f), 90, 6.8f, 0.30f, 1.6f, 0.38f, false);
                    SpawnBurst(center + Vector3.up * 1.1f, new Color(1.00f, 0.62f, 0.18f, 1f), Color.white, 48, 4.4f, 0.22f, 1.3f, 0.25f, false);
                }
            }
            else if (s.FinalOutcome == "LOSE")
            {
                TriggerShake(0.55f, 0.30f);
                // Fiery defeat sparks & embers
                SpawnBurst(center, new Color(1.00f, 0.32f, 0.10f, 1f), new Color(1.00f, 0.76f, 0.22f, 1f), 65, 4.8f, 0.24f, 1.25f, 0.12f, false);
                SpawnBurst(center + Vector3.up * 0.3f, new Color(1.00f, 0.18f, 0.14f, 1f), new Color(1.00f, 0.55f, 0.18f, 1f), 32, 2.6f, 0.18f, 1.5f, -0.22f, false);
            }
        }

        public static void Tick()
        {
            EnsureHooks();
            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.08f);
            if (dt <= 0f) return;

            var s = BattleManager.Active;
            bool active = s != null && s.Phase != BattlePhase.Finished;

            if (active)
            {
                // Rhythmic hop physics
                float prevY = _bounceY;
                _bounceVel -= 15.5f * dt;
                _bounceY += _bounceVel * dt;
                if (_bounceY < 0f)
                {
                    if (prevY > 0.04f)
                        _squashVel -= 4.2f; // Landing squash impact!
                    _bounceY = 0f;
                    _bounceVel = 0f;
                }

                // Spring-damper squash & stretch
                float stiffness = 95f;
                float damping = 12f;
                _squashVel += (-stiffness * _squash - damping * _squashVel) * dt;
                _squash = Mathf.Clamp(_squash + _squashVel * dt, -0.22f, 0.24f);

                ApplyMobSquash(s);
            }
            else
            {
                _bounceY = 0f;
                _bounceVel = 0f;
                _squash = 0f;
                _squashVel = 0f;
                RestoreMobScale();
            }

            var cam = Camera.main;
            if (cam == null) return;

            if (active)
            {
                if (_baseFov < 10f) _baseFov = cam.fieldOfView;
                _fovBoost = Mathf.MoveTowards(_fovBoost, 0f, dt * 10f);
                cam.fieldOfView = _baseFov + _fovBoost;

                float now = Time.unscaledTime;
                if (now < _shakeEnd && _shakeEnd > _shakeStart)
                {
                    float frac = Mathf.Clamp01((_shakeEnd - now) / (_shakeEnd - _shakeStart));
                    float amp = _shakeAmp * frac * frac;
                    Vector3 desired = new Vector3(
                        Mathf.Sin(now * 67f) * amp * 0.55f,
                        Mathf.Cos(now * 53f) * amp * 0.55f,
                        0f);
                    cam.transform.localPosition += (desired - _lastShakeOffset);
                    _lastShakeOffset = desired;
                }
                else if (_lastShakeOffset.sqrMagnitude > 0.00001f)
                {
                    cam.transform.localPosition -= _lastShakeOffset;
                    _lastShakeOffset = Vector3.zero;
                    _shakeAmp = 0f;
                }
            }
            else
            {
                if (_lastShakeOffset.sqrMagnitude > 0.00001f)
                {
                    cam.transform.localPosition -= _lastShakeOffset;
                    _lastShakeOffset = Vector3.zero;
                }
                if (_baseFov > 10f)
                {
                    cam.fieldOfView = _baseFov;
                    _baseFov = -1f;
                }
            }
        }

        private static void ApplyMobSquash(BattleSession s)
        {
            if (s == null || s.MobGo == null || !Cfg.Current.ColdFx)
            {
                RestoreMobScale();
                return;
            }

            if (_scaledMobGo != null && _scaledMobGo.Pointer != s.MobGo.Pointer)
                RestoreMobScale();

            if (_scaledMobGo == null)
            {
                _scaledMobGo = s.MobGo;
                _savedMobScale = s.MobGo.transform.localScale;
            }

            // Keep Gordo squash subtle so massive Gordo never clips ground
            float mul = s.Plan.IsGordo ? 0.35f : 1.0f;
            float sy = 1f + _squash * mul;
            float sxz = 1f - _squash * 0.45f * mul;
            s.MobGo.transform.localScale = new Vector3(
                _savedMobScale.x * sxz,
                _savedMobScale.y * sy,
                _savedMobScale.z * sxz);
        }

        private static void RestoreMobScale()
        {
            if (_scaledMobGo != null)
            {
                try { _scaledMobGo.transform.localScale = _savedMobScale; } catch { }
                _scaledMobGo = null;
            }
        }

        private static Material GetParticleMaterial(bool snowflake)
        {
            if (snowflake)
            {
                if (_matSnowParticle != null) return _matSnowParticle;
                var sh = Shader.Find("Sprites/Default");
                if (sh == null) sh = Shader.Find("Particles/Standard Unlit");
                if (sh == null) return null;
                var mat = new Material(sh);
                mat.hideFlags = HideFlags.HideAndDontSave;
                var tex = UiKit.LoadGuiTexture("snowflake.png", FilterMode.Point, TextureWrapMode.Clamp);
                if (tex != null) mat.mainTexture = tex;
                mat.color = Color.white;
                KeptMaterials.Add(mat);
                _matSnowParticle = mat;
                return _matSnowParticle;
            }
            else
            {
                if (_matGlowParticle != null) return _matGlowParticle;
                var sh = Shader.Find("Sprites/Default");
                if (sh == null) sh = Shader.Find("Particles/Standard Unlit");
                if (sh == null) return null;
                var mat = new Material(sh);
                mat.hideFlags = HideFlags.HideAndDontSave;
                var spr = UiKit.SoftGlowSprite;
                if (spr != null && spr.texture != null) mat.mainTexture = spr.texture;
                mat.color = Color.white;
                KeptMaterials.Add(mat);
                _matGlowParticle = mat;
                return _matGlowParticle;
            }
        }

        private static void SpawnBurst(Vector3 pos, Color colorA, Color colorB, int count, float speed, float size, float lifetime, float gravity, bool snowflake)
        {
            if (pos == Vector3.zero) return;
            try
            {
                if (_fxRoot == null)
                {
                    _fxRoot = new GameObject("FreestyleBattle_FxRoot");
                    Object.DontDestroyOnLoad(_fxRoot);
                    _fxRoot.hideFlags = HideFlags.HideAndDontSave;
                }

                var go = new GameObject(snowflake ? "SnowBurst" : "Burst");
                go.transform.SetParent(_fxRoot.transform, false);
                go.transform.position = pos;

                var ps = go.AddComponent<ParticleSystem>();
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = ps.main;
                main.duration = lifetime;
                main.loop = false;
                main.startLifetimeMultiplier = lifetime;
                main.startSpeedMultiplier = speed;
                main.startSizeMultiplier = size;
                main.startColor = new ParticleSystem.MinMaxGradient(colorA, colorB);
                main.gravityModifierMultiplier = gravity;
                main.maxParticles = count + 12;

                var em = ps.emission;
                em.enabled = true;
                em.rateOverTimeMultiplier = 0f;

                var shape = ps.shape;
                shape.radius = snowflake ? 1.4f : 0.65f;

                var ren = go.GetComponent<ParticleSystemRenderer>();
                if (ren != null)
                {
                    var mat = GetParticleMaterial(snowflake);
                    if (mat != null) ren.material = mat;
                }

                ps.Emit(count);
                Object.Destroy(go, lifetime + 1.2f);
            }
            catch { }
        }
    }
}
