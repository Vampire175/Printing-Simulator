using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Put this on a RawImage (your "Palete"). Draws with a black pen using mouse or touch.
namespace VampireStudios.Player
{
    [RequireComponent(typeof(RawImage))]
    public class DrawingPad : MonoBehaviour, IPointerDownHandler, IDragHandler,
                          IPointerUpHandler, IInitializePotentialDragHandler
    {
        public Color32 paperColor = new Color32(255, 255, 255, 255);
        public Color32 penColor = new Color32(0, 0, 0, 255);
        public float penSize = 5f;        // line width in UI units
        public Color32 guideColor = new Color32(190, 190, 190, 255);
        public float guideSize = 4f;

        // The drawn lines, in "pad units": the pad is 8 units tall, (0,0) is its center
        public readonly List<List<Vector2>> Strokes = new List<List<Vector2>>();

        RawImage image;
        RectTransform rt;
        Texture2D texture;
        Color32[] pixels;
        List<Vector2> guide;
        Vector2 lastPixel;
        int activePointer;
        bool drawing, dirty;

        void Awake()
        {
            image = GetComponent<RawImage>();
            rt = (RectTransform)transform;
        }

        void Start() => CreateTexture();

        void CreateTexture()
        {
            if (texture != null) return;
            Rect r = rt.rect;
            if (r.width < 1f || r.height < 1f) return;

            float scale = image.canvas.scaleFactor;
            scale = Mathf.Min(scale, 2048f / Mathf.Max(r.width, r.height));
            int w = Mathf.Max(1, Mathf.RoundToInt(r.width * scale));
            int h = Mathf.Max(1, Mathf.RoundToInt(r.height * scale));

            texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            pixels = new Color32[w * h];
            image.texture = texture;
            image.color = Color.white;
            Repaint();
        }

        // Shows a faint trace line. Points are in pad units.
        public void SetGuide(List<Vector2> padPoints)
        {
            guide = padPoints;
            CreateTexture();
            Clear();
        }

        // Hook this to a UI Button's OnClick (or use TraceChallenge.ResetChallenge)
        public void Clear()
        {
            Strokes.Clear();
            drawing = false;
            if (texture != null) Repaint();
        }

        void Repaint()
        {
            for (int i = 0; i < pixels.Length; i++) pixels[i] = paperColor;

            if (guide != null && guide.Count > 0)
            {
                float s = rt.rect.height / 8f;
                float radius = PixelRadius(guideSize);
                Vector2 prev = ToPixel(guide[0] * s + rt.rect.center);
                Stamp(prev, guideColor, radius);
                for (int i = 1; i < guide.Count; i++)
                {
                    Vector2 p = ToPixel(guide[i] * s + rt.rect.center);
                    Line(prev, p, guideColor, radius);
                    prev = p;
                }
            }
            dirty = true;
        }

        public void OnInitializePotentialDrag(PointerEventData e) => e.useDragThreshold = false;

        public void OnPointerDown(PointerEventData e)
        {
            if (drawing || e.button != PointerEventData.InputButton.Left) return;
            CreateTexture();
            if (texture == null || !GetPoint(e, out Vector2 local)) return;

            drawing = true;
            activePointer = e.pointerId;
            Strokes.Add(new List<Vector2>());
            lastPixel = ToPixel(local);
            AddPoint(local);
            Stamp(lastPixel, penColor, PixelRadius(penSize));
        }

        public void OnDrag(PointerEventData e)
        {
            if (!drawing || e.pointerId != activePointer || !GetPoint(e, out Vector2 local)) return;

            Vector2 pixel = ToPixel(local);
            Line(lastPixel, pixel, penColor, PixelRadius(penSize));
            lastPixel = pixel;
            AddPoint(local);
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == activePointer) drawing = false;
        }

        void OnDisable() => drawing = false;

        // Pointer position inside the pad, kept within its edges
        bool GetPoint(PointerEventData e, out Vector2 local)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rt, e.position, e.pressEventCamera, out local)) return false;
            Rect r = rt.rect;
            local.x = Mathf.Clamp(local.x, r.xMin, r.xMax);
            local.y = Mathf.Clamp(local.y, r.yMin, r.yMax);
            return true;
        }

        Vector2 ToPixel(Vector2 local)
        {
            Rect r = rt.rect;
            return new Vector2((local.x - r.xMin) / r.width * texture.width,
                               (local.y - r.yMin) / r.height * texture.height);
        }

        void AddPoint(Vector2 local) =>
            Strokes[Strokes.Count - 1].Add((local - rt.rect.center) * (8f / rt.rect.height));

        float PixelRadius(float uiSize) => uiSize * 0.5f * texture.height / rt.rect.height;

        void Line(Vector2 a, Vector2 b, Color32 color, float radius)
        {
            float step = Mathf.Max(0.5f, radius * 0.4f);
            int count = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b) / step));
            for (int i = 1; i <= count; i++) Stamp(Vector2.Lerp(a, b, i / (float)count), color, radius);
        }

        void Stamp(Vector2 c, Color32 color, float radius)
        {
            int w = texture.width, h = texture.height;
            int xMin = Mathf.Max(0, Mathf.FloorToInt(c.x - radius - 1));
            int xMax = Mathf.Min(w - 1, Mathf.CeilToInt(c.x + radius + 1));
            int yMin = Mathf.Max(0, Mathf.FloorToInt(c.y - radius - 1));
            int yMax = Mathf.Min(h - 1, Mathf.CeilToInt(c.y + radius + 1));

            for (int y = yMin; y <= yMax; y++)
                for (int x = xMin; x <= xMax; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), c);
                    float coverage = Mathf.Clamp01(radius - d + 0.5f);   // soft edge
                    if (coverage <= 0f) continue;
                    Color32 target = Color32.Lerp(paperColor, color, coverage);
                    int i = y * w + x;
                    // only darken, so a soft edge never lightens ink already there
                    if (Brightness(target) < Brightness(pixels[i])) pixels[i] = target;
                }
            dirty = true;
        }

        static int Brightness(Color32 c) => c.r + c.g + c.b;

        void LateUpdate()
        {
            if (!dirty || texture == null) return;
            texture.SetPixels32(pixels);
            texture.Apply();
            dirty = false;
        }

        void OnDestroy()
        {
            if (texture != null) Destroy(texture);
        }
    }
}