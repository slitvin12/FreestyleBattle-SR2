using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;
using static FreestyleBattle.Stage;
using Object = UnityEngine.Object;

namespace FreestyleBattle
{
    public enum BubbleStyle
    {
        Intro,
        Rap,
        Hostile,
        Fear
    }

    public static class SlimeBubbles
    {
        private sealed class Slot
        {
            public Transform Root;
            public float StartTime;
            public float Duration;
            public float VerticalOffset;
            public float PulseAt;
            public GameObject Go;
            public RectTransform Rt;
            public CanvasGroup Group;
            public Image Glow;
            public Image Border;
            public Image Fill;
            public Image TailBorder;
            public Image TailFill;
            public TextMeshProUGUI HeaderText;
            public RectTransform HeaderRt;
            public TextMeshProUGUI Text;
            public RectTransform TextRt;
        }

        private const int MaxSlots = 3;
        private static readonly List<Slot> Active = new List<Slot>(MaxSlots);
        private static GameObject _canvasGo;
        private static RectTransform _canvasRt;

        public static void SayWithHeader(Transform target, string header, string text, BubbleStyle style, float duration = 3.2f)
        {
            Say(target, text, style, duration, header);
        }

        public static void Say(Transform target, string text, BubbleStyle style, float duration = 3.2f, string header = null)
        {
            if (target == null || string.IsNullOrWhiteSpace(text) || Camera.main == null) return;
            EnsureCanvas();

            Slot slot = null;
            for (int i = 0; i < Active.Count; i++)
            {
                if (Active[i].Root != null && Active[i].Root.Pointer == target.Pointer)
                {
                    slot = Active[i];
                    break;
                }
            }
            if (slot == null)
            {
                if (Active.Count >= MaxSlots)
                {
                    DestroySlot(Active[0]);
                    Active.RemoveAt(0);
                }
                slot = CreateSlot();
                Active.Add(slot);
            }

            slot.Root = target;
            slot.StartTime = Time.unscaledTime;
            slot.Duration = Math.Max(1.0f, duration);
            slot.VerticalOffset = ComputeVerticalOffset(target);
            slot.PulseAt = -10f;

            var font = UiKit.GetFont(_canvasGo);
            if (font != null)
            {
                slot.Text.font = font;
                slot.HeaderText.font = font;
            }

            bool hasHeader = !string.IsNullOrWhiteSpace(header);
            slot.HeaderText.gameObject.SetActive(hasHeader);
            if (hasHeader)
                slot.HeaderText.text = UiKit.Sanitize(font, header.Trim());
            slot.Text.text = UiKit.Sanitize(font, text.Trim());

            Color borderCol = style switch
            {
                BubbleStyle.Hostile => Red,
                BubbleStyle.Fear => Mint,
                BubbleStyle.Rap => Pink,
                _ => Gold
            };
            Color headerCol = style switch
            {
                BubbleStyle.Hostile => Red,
                BubbleStyle.Fear => Mint,
                BubbleStyle.Rap => Gold,
                _ => Gold
            };
            Color fillCol = style switch
            {
                BubbleStyle.Hostile => new Color(0.18f, 0.08f, 0.14f, 0.96f),
                BubbleStyle.Fear => new Color(0.09f, 0.14f, 0.24f, 0.96f),
                _ => new Color(Base.r, Base.g, Base.b, 0.96f)
            };

            slot.Border.color = borderCol;
            slot.Fill.color = fillCol;
            slot.TailBorder.color = borderCol;
            slot.TailFill.color = fillCol;
            slot.Glow.color = new Color(borderCol.r, borderCol.g, borderCol.b, 0.24f);
            slot.HeaderText.color = headerCol;

            slot.Text.ForceMeshUpdate();
            Vector2 bodyPref = slot.Text.GetPreferredValues(slot.Text.text, 420f, 180f);
            float headerW = 0f;
            float headerH = 0f;
            if (hasHeader)
            {
                slot.HeaderText.ForceMeshUpdate();
                Vector2 hp = slot.HeaderText.GetPreferredValues(slot.HeaderText.text, 420f, 36f);
                headerW = hp.x;
                headerH = 26f;
            }

            float w = Mathf.Clamp(Mathf.Max(bodyPref.x, headerW) + 44f, 185f, 470f);
            float h = Mathf.Clamp(bodyPref.y + headerH + 34f, hasHeader ? 78f : 62f, 224f);
            slot.Rt.sizeDelta = new Vector2(w, h);
            slot.Glow.rectTransform.sizeDelta = new Vector2(w + 48f, h + 40f);

            if (hasHeader)
            {
                slot.HeaderRt.offsetMin = new Vector2(14f, h - 38f);
                slot.HeaderRt.offsetMax = new Vector2(-14f, -8f);
                slot.TextRt.offsetMin = new Vector2(14f, 10f);
                slot.TextRt.offsetMax = new Vector2(-14f, -34f);
            }
            else
            {
                slot.TextRt.offsetMin = new Vector2(14f, 10f);
                slot.TextRt.offsetMax = new Vector2(-14f, -10f);
            }
        }

        public static void PulseTarget(Transform target)
        {
            if (target == null || Active.Count == 0) return;
            for (int i = 0; i < Active.Count; i++)
            {
                if (Active[i].Root != null && Active[i].Root.Pointer == target.Pointer)
                {
                    Active[i].PulseAt = Time.unscaledTime;
                    break;
                }
            }
        }

        private static float ComputeVerticalOffset(Transform target)
        {
            if (target == null) return 1.35f;
            float scaleY = Math.Max(Math.Abs(target.lossyScale.y), Math.Abs(target.localScale.y));
            if (scaleY < 0.25f) scaleY = 1.0f;

            bool isGordo = false;
            try
            {
                if (target.GetComponent<GordoEat>() != null || target.GetComponentInParent<GordoEat>() != null)
                    isGordo = true;
            }
            catch { }

            if (isGordo || scaleY >= 3.0f)
                return Mathf.Clamp(Mathf.Max(3.45f, scaleY * 1.12f), 3.35f, 6.2f);

            if (scaleY >= 1.45f) // Largo
                return Mathf.Clamp(scaleY * 1.18f + 0.35f, 1.85f, 2.85f);

            return Mathf.Clamp(scaleY * 1.15f + 0.25f, 1.25f, 1.85f);
        }

        public static void Tick()
        {
            if (Active.Count == 0) return;
            Camera cam = Camera.main;
            if (cam == null || _canvasRt == null)
            {
                Clear();
                return;
            }

            float now = Time.unscaledTime;
            for (int i = Active.Count - 1; i >= 0; i--)
            {
                var s = Active[i];
                float age = now - s.StartTime;
                if (s.Root == null || age >= s.Duration)
                {
                    DestroySlot(s);
                    Active.RemoveAt(i);
                    continue;
                }

                Vector3 worldPos = s.Root.position + Vector3.up * s.VerticalOffset;
                Vector3 sp = cam.WorldToScreenPoint(worldPos);
                if (sp.z <= 0.2f)
                {
                    s.Go.SetActive(false);
                    continue;
                }

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRt, new Vector2(sp.x, sp.y), null, out var lp))
                {
                    // Offset to the right during battle so the slime's face stays clear & framed like the show
                    if (BattleManager.IsActive) lp.x += 185f;
                    lp.y += 24f + Mathf.Sin(age * 3.6f) * 4.0f;
                    float edge = _canvasRt.rect.height * 0.5f;
                    float height = s.Rt.sizeDelta.y * 1.06f;
                    lp.x = Mathf.Clamp(lp.x, -640f, 490f);
                    lp.y = BattleManager.IsActive
                        ? Mathf.Clamp(lp.y, -edge + 455f, edge - 220f - height)
                        : Mathf.Clamp(lp.y, -edge + 229f, edge - 112f - height);
                    s.Rt.anchoredPosition = lp;
                }

                // Elastic pop-in (BackOut) + optional rap beat pulse
                float pop;
                if (age < 0.18f)
                {
                    float t = age / 0.18f;
                    float inv = t - 1f;
                    const float c1 = 1.70158f;
                    const float c3 = c1 + 1f;
                    float backOut = 1f + c3 * inv * inv * inv + c1 * inv * inv;
                    pop = Mathf.Lerp(0.45f, 1.0f, backOut);
                }
                else
                {
                    pop = 1.0f;
                }

                float pulseAge = now - s.PulseAt;
                if (pulseAge >= 0f && pulseAge < 0.14f)
                    pop *= 1f + 0.055f * (1f - pulseAge / 0.14f);

                float rem = s.Duration - age;
                float alpha = age < 0.10f
                    ? Mathf.Clamp01(age / 0.10f)
                    : (rem < 0.30f ? Mathf.Clamp01(rem / 0.30f) : 1.0f);

                s.Go.SetActive(true);
                s.Group.alpha = alpha;
                s.Rt.localScale = new Vector3(pop, pop, 1f);
            }
        }

        public static void Clear()
        {
            for (int i = Active.Count - 1; i >= 0; i--)
                DestroySlot(Active[i]);
            Active.Clear();
        }

        private static void EnsureCanvas()
        {
            if (_canvasGo != null) return;
            _canvasGo = UiKit.CreateCanvas("FreestyleBattle_BubblesCanvas", 42, false);
            _canvasRt = _canvasGo.GetComponent<RectTransform>();
        }

        private static Slot CreateSlot()
        {
            var go = new GameObject("Bubble");
            var rt = go.AddComponent<RectTransform>();
            rt.SetParent(_canvasRt, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0f);

            var cg = go.AddComponent<CanvasGroup>();

            var glowImg = UiKit.MakeImage("Glow", rt, UiKit.SoftGlowSprite, new Color(Mint.r, Mint.g, Mint.b, 0.24f), Vector2.zero, new Vector2(260f, 110f));
            glowImg.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            glowImg.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            glowImg.rectTransform.anchoredPosition = Vector2.zero;

            var border = go.AddComponent<Image>();
            border.sprite = UiKit.RoundedSprite;
            border.type = Image.Type.Sliced;
            border.raycastTarget = false;

            var tailBorder = UiKit.MakeImage("TailBorder", rt, UiKit.TriangleDownSprite, Gold, Vector2.zero, new Vector2(22f, 14f));
            tailBorder.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            tailBorder.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            tailBorder.rectTransform.pivot = new Vector2(0.5f, 1f);
            tailBorder.rectTransform.anchoredPosition = new Vector2(0f, 2f);

            var fillGo = new GameObject("Fill");
            var fillRt = fillGo.AddComponent<RectTransform>();
            fillRt.SetParent(rt, false);
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(3f, 3f);
            fillRt.offsetMax = new Vector2(-3f, -3f);
            var fillImg = fillGo.AddComponent<Image>();
            fillImg.sprite = UiKit.RoundedSprite;
            fillImg.type = Image.Type.Sliced;
            fillImg.raycastTarget = false;

            var tailFill = UiKit.MakeImage("TailFill", rt, UiKit.TriangleDownSprite, Base, Vector2.zero, new Vector2(16f, 11f));
            tailFill.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            tailFill.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            tailFill.rectTransform.pivot = new Vector2(0.5f, 1f);
            tailFill.rectTransform.anchoredPosition = new Vector2(0f, 4f);

            var hdrGo = new GameObject("Header");
            var hdrRt = hdrGo.AddComponent<RectTransform>();
            hdrRt.SetParent(fillRt, false);
            hdrRt.anchorMin = Vector2.zero;
            hdrRt.anchorMax = Vector2.one;
            hdrRt.offsetMin = new Vector2(14f, 34f);
            hdrRt.offsetMax = new Vector2(-14f, -6f);
            var hdrTmp = hdrGo.AddComponent<TextMeshProUGUI>();
            hdrTmp.richText = false;
            hdrTmp.fontSize = 17f;
            hdrTmp.fontStyle = FontStyles.Bold;
            hdrTmp.color = Gold;
            hdrTmp.alignment = TextAlignmentOptions.Center;
            hdrTmp.enableWordWrapping = false;
            hdrTmp.overflowMode = TextOverflowModes.Overflow;
            hdrTmp.raycastTarget = false;

            var textGo = new GameObject("Text");
            var textRt = textGo.AddComponent<RectTransform>();
            textRt.SetParent(fillRt, false);
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(14f, 10f);
            textRt.offsetMax = new Vector2(-14f, -10f);
            var tmp = textGo.AddComponent<TextMeshProUGUI>();
            tmp.richText = false;
            tmp.fontSize = 20f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = Paper;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;

            return new Slot
            {
                Go = go,
                Rt = rt,
                Group = cg,
                Glow = glowImg,
                Border = border,
                Fill = fillImg,
                TailBorder = tailBorder,
                TailFill = tailFill,
                HeaderText = hdrTmp,
                HeaderRt = hdrRt,
                Text = tmp,
                TextRt = textRt
            };
        }

        private static void DestroySlot(Slot s)
        {
            if (s != null && s.Go != null)
                Object.Destroy(s.Go);
        }
    }
}
