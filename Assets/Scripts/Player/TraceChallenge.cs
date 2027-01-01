using System.Collections.Generic;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VampireStudios.NPC;
namespace VampireStudios.Player
{
    public class TraceChallenge : MonoBehaviour
    {
        // New shapes go at the end, because the scene saves these as numbers.
        public enum Shape { Circle, Square, Triangle, Star, Heart, Custom, Diamond, Hexagon, Cross, Arrow, Lightning }

        // One more VIP design unlocks at each rank above the first, in this order.
        public static readonly Shape[] VipShapes = { Shape.Heart, Shape.Diamond, Shape.Hexagon, Shape.Cross, Shape.Arrow, Shape.Lightning };
        const float vipChance = 0.15f;
        const int vipPay = 3;
        public int PayMultiplier { get; private set; } = 1;

        static TraceChallenge instance;
        public static TraceChallenge Instance
        {
            get
            {
                // also finds it while the computer UI is switched off
                if (instance == null) instance = FindFirstObjectByType<TraceChallenge>(FindObjectsInactive.Include);
                return instance;
            }
        }

        [Header("References")]
        public DrawingPad pad;                 // auto-found on the same object if empty
        public TMP_Text scoreText;             // optional
        public GameObject[] orderUi;           // Done, Clear and score label: shown only while an order is active
        public Transform spawnPoint;           // where the optional preview model appears
        public Material modelMaterial;         // preview model material (assign for device builds)

        [Header("Orders")]
        // Trace shape for each product (index = the order's imageIndex)
        public Shape[] shapesByProduct = { Shape.Circle, Shape.Square, Shape.Triangle, Shape.Star };
        public bool allowRetryAfterSubmit = false;   // Clear button works after Done?
        public bool showPreviewModel = false;        // spawn a spinning preview after Done (the printed object already uses the drawing)

        [Header("Trace")]
        public Shape shape = Shape.Star;       // used when no order is set (testing)
        public float size = 1.5f;              // pad is 8 units tall; shrinks automatically if the pad is narrow
        public List<Vector2> customPoints = new List<Vector2>();  // pad units; repeat first point to close

        [Header("Scoring (pad units, the pad is 8 units tall)")]
        public float tolerance = 0.3f;         // within this distance of the trace = full marks
        public float maxError = 0.7f;          // farther than this = zero marks
        public float minScore = 70f;           // a raw match score at or below this gives 0% accuracy
        public float fullMarksScore = 98f;     // a raw match score at or above this gives 100% accuracy
        public UnityEvent<float> onSubmitted;  // gets the accuracy 0-100

        [Header("Difficulty (tolerance and maxError above are the lowest-rank values)")]
        public RankSystem rankSystem;          // auto-found if empty
        public float hardTolerance = 0.15f;    // tolerance at the highest rank
        public float hardMaxError = 0.4f;      // max error at the highest rank
        [Range(0f, 1f)] public float wavesFrom = 0.4f;   // 0.4 = about Gold I onwards
        public float waveHeight = 0.18f;       // wave size at the highest rank; 0 = no waves
        public float waveLength = 0.7f;        // smaller = more waves
        [Range(-1f, 1f)] public float testDifficulty = -1f;   // 0 to 1 to test; -1 = use rank

        [Header("Pencil Sound")]
        public AudioClip pencilSound;          // a short loopable scratching clip
        [Range(0f, 1f)] public float pencilVolume = 0.6f;

        [Header("3D Model")]
        public float depth = 0.8f;
        public float strokeWidth = 0.35f;      // thickness for open lines
        public float closeGap = 0.8f;
        public float modelScale = 0.05f;       // preview only: pad units -> world units
        public float spinSpeed = 30f;
        public Color modelColor = new Color(1f, 0.6f, 0.1f);

        [Header("Printed Object")]
        public bool printDrawnModel = true;    // the printed object gets the shape the player drew
        public bool autoOrient = true;         // lay the drawing flat if the original model is a flat plate
        public Vector3 printedModelEuler = Vector3.zero;   // extra rotation if the shape comes out turned the wrong way

        public bool HasSubmitted { get; private set; }
        public int Accuracy { get; private set; }   // 0-100, valid when HasSubmitted
        public Mesh DrawnMesh { get; private set; } // mesh of the drawing, valid when HasSubmitted

        List<Vector2> trace;
        GameObject previewModel;
        bool started, hasOrder, refreshOnEnable;
        float difficulty;                      // 0 = lowest rank, 1 = highest; fixed per order
        AudioSource pencil;
        int lastPointCount;
        float lastDrawTime = -1f;
        [SerializeField] private Button print;
        void Awake()
        {
            instance = this;
            if (pad == null) pad = GetComponent<DrawingPad>();
            if (pencilSound != null)
            {
                pencil = gameObject.AddComponent<AudioSource>();
                pencil.clip = pencilSound;
                pencil.loop = true;
                pencil.playOnAwake = false;
                pencil.spatialBlend = 0f;      // 2D sound
                pencil.volume = pencilVolume;
            }
        }

        void Start()
        {
            started = true;
            Refresh();
        }

        void OnEnable()
        {
            if (started && refreshOnEnable) Refresh();
        }

        void OnDisable()
        {
            if (pencil != null) pencil.Stop();
            lastDrawTime = -1f;
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
            DiscardMesh();
        }

        void Update()
        {
            if (previewModel != null && spinSpeed != 0f)
                previewModel.transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);
            UpdatePencilSound();
            var strokes = pad.Strokes.FindAll(s => s.Count > 1);
            if (strokes.Count == 0)
            {
                print.interactable = false;
            }
            else
            {
                var printers = VampireStudios.Systems.TableDataManager.printers;
 print.interactable = printers.Count == 0 || (!printers[0].NeedsRepair && !printers[0].isPrinting);
            }
        }

        // Plays only while new points are being added, so holding still is silent
        void UpdatePencilSound()
        {
            if (pencil == null) return;
            int points = 0;
            foreach (var stroke in pad.Strokes) points += stroke.Count;
            if (pad.enabled && points > lastPointCount) lastDrawTime = Time.unscaledTime;
            lastPointCount = points;

            bool drawing = pad.enabled && lastDrawTime >= 0f && Time.unscaledTime - lastDrawTime < 0.12f;
            if (drawing && !pencil.isPlaying)
            {
                pencil.UnPause();
                if (!pencil.isPlaying) pencil.Play();
            }
            else if (!drawing && pencil.isPlaying) pencil.Pause();
        }

        // ---------------------------------------------------------------- order state

        // Called by NPCOrder when the player accepts an order
        public void SetOrder(int productIndex)
        {
            hasOrder = true;
            shape = ShapeForProduct(productIndex);
            difficulty = CurrentDifficulty();
            RollVip();
            ResetDrawingState();
            RefreshNowOrLater();
        }

        // Called by NPCOrder when the order is rejected or the customer leaves
        public void ClearOrder()
        {
            hasOrder = false;
            PayMultiplier = 1;
            ResetDrawingState();
            RefreshNowOrLater();
        }

        // Called by PrintModel when printing starts
        public void FinishOrder() => ClearOrder();

        // PrintModel takes ownership of the mesh when printing starts
        public Mesh TakeDrawnMesh()
        {
            Mesh m = DrawnMesh;
            DrawnMesh = null;
            return m;
        }

        // Called by FilamentChecker when Print is pressed too early
        public void AskToDrawFirst() => Say("Draw the trace and press Done before printing");

        void ResetDrawingState()
        {
            HasSubmitted = false;
            Accuracy = 0;
            DestroyPreview();
            DiscardMesh();
        }

        void RefreshNowOrLater()
        {
            // If the computer UI is off, the pad is refreshed the next time it opens
            if (started && isActiveAndEnabled) Refresh();
            else refreshOnEnable = true;
        }

        void Refresh()
        {
            refreshOnEnable = false;
            if (hasOrder) BuildGuide(); else ShowIdle();
        }

        void RollVip()
        {
            PayMultiplier = 1;
            if (!VampireStudios.Systems.TutorialSystem.isTutorialFinished) return;
            if (rankSystem == null) rankSystem = FindFirstObjectByType<RankSystem>(FindObjectsInactive.Include);
            if (rankSystem == null) return;
            int unlocked = Mathf.Min(rankSystem.RankNow(), VipShapes.Length);
            if (unlocked <= 0 || UnityEngine.Random.value >= vipChance) return;
            shape = VipShapes[UnityEngine.Random.Range(0, unlocked)];
            PayMultiplier = vipPay;
            VampireStudios.Systems.GameJuice.Cheer($"VIP DESIGN: {shape.ToString().ToUpper()}  x{vipPay} PAY!");
        }

        float CurrentDifficulty()
        {
            if (testDifficulty >= 0f) return testDifficulty;
            if (rankSystem == null) rankSystem = FindFirstObjectByType<RankSystem>(FindObjectsInactive.Include);
            if (rankSystem == null || rankSystem.RankCount < 2) return 0f;
            return rankSystem.RankNow() / (float)(rankSystem.RankCount - 1);
        }

        void BuildGuide()
        {
            trace = BuildTrace();
            Canvas.ForceUpdateCanvases();
            pad.enabled = true;
            pad.SetGuide(trace);
            SetOrderUi(true);
            Say(PayMultiplier > 1 ? $"VIP {shape}: pays x{PayMultiplier}. Trace it, then press Done" : "Trace the shape, then press Done");
        }

        // No active order: blank locked pad, no trace, no buttons
        void ShowIdle()
        {
            trace = null;
            Canvas.ForceUpdateCanvases();
            pad.enabled = false;
            pad.SetGuide(null);
            SetOrderUi(false);
        }

        void SetOrderUi(bool on)
        {
            if (orderUi == null) return;
            foreach (var go in orderUi) if (go != null) go.SetActive(on);
        }

        Shape ShapeForProduct(int index)
        {
            if (shapesByProduct != null && index >= 0 && index < shapesByProduct.Length)
                return shapesByProduct[index];
            return (Shape)(Mathf.Abs(index) % 5);
        }

        // ---------------------------------------------------------------- buttons

        // Hook to the Done button


     
     
        public void Submit()
        {
            if (!hasOrder || HasSubmitted) return;
            var strokes = pad.Strokes.FindAll(s => s.Count > 1);
            if (strokes.Count == 0) { Say("Draw something first"); return; }

            float tol = Mathf.Max(0.02f, Mathf.Lerp(tolerance, hardTolerance, difficulty));
            float max = Mathf.Max(Mathf.Lerp(maxError, hardMaxError, difficulty), tol + 0.1f);     // guards against a max error smaller than the tolerance
            float score = ShapeMatcher.Score(trace, strokes, tol, max, out _, out _);
            float full = Mathf.Max(fullMarksScore, minScore + 1f);
            Accuracy = Mathf.Clamp(Mathf.RoundToInt(Mathf.InverseLerp(minScore, full, score) * 100f), 0, 100);
            HasSubmitted = true;
            pad.enabled = false;   // lock the pad

            DiscardMesh();
            DrawnMesh = DrawingMeshBuilder.Build(strokes, depth, strokeWidth, closeGap);

            Say($"Accuracy {Accuracy}%  (the customer pays {Accuracy}%). Now press Print.");
            onSubmitted?.Invoke(Accuracy);
 if (Accuracy >= 90) VampireStudios.Systems.GameJuice.Cheer("PERFECT TRACE!");
            if (showPreviewModel) SpawnPreview();
        }

        // Hook to the Clear button
        public void ResetChallenge()
        {
            if (!hasOrder) return;
            if (HasSubmitted && !allowRetryAfterSubmit) { Say("Already submitted. Press Print."); return; }
            ResetDrawingState();
            pad.enabled = true;
            pad.Clear();
            Say("Trace the shape, then press Done");
        }

        // ---------------------------------------------------------------- printed object

        // Gives the printed object the shape the player drew. Called by PrintModel when the print finishes.
        public void ApplyDrawnMesh(GameObject printed, Mesh drawn)
        {
            if (drawn == null) return;
            MeshFilter filter = printed != null ? printed.GetComponent<MeshFilter>() : null;
            if (filter == null && printed != null) filter = printed.GetComponentInChildren<MeshFilter>();
            if (!printDrawnModel || filter == null || filter.sharedMesh == null)
            {
                if (printDrawnModel)
                Destroy(drawn);
                return;
            }

            Bounds original = filter.sharedMesh.bounds;

            Quaternion rot = Quaternion.Euler(printedModelEuler);
            if (autoOrient) rot *= FlatAxisRotation(original.size);

            Mesh m = Instantiate(drawn);
            m.name = "DrawnPrintedMesh";
            Vector3[] v = m.vertices;
            Vector3 min = Vector3.one * float.MaxValue, max = Vector3.one * float.MinValue;
            for (int i = 0; i < v.Length; i++)
            {
                v[i] = rot * v[i];
                min = Vector3.Min(min, v[i]);
                max = Vector3.Max(max, v[i]);
            }
            // fit inside the original model's size, centred where the original was centred
            Vector3 center = (min + max) * 0.5f;
            float drawnMax = Mathf.Max(max.x - min.x, max.y - min.y, max.z - min.z, 0.0001f);
            float originalMax = Mathf.Max(original.size.x, original.size.y, original.size.z, 0.0001f);
            float scale = originalMax / drawnMax;
            for (int i = 0; i < v.Length; i++) v[i] = (v[i] - center) * scale + original.center;
            m.vertices = v;
            m.RecalculateNormals();
            m.RecalculateBounds();
            filter.sharedMesh = m;

            Destroy(drawn);

            // pickup and delivery need a collider that matches the new shape
            foreach (Collider col in printed.GetComponents<Collider>())
            {
                if (col is BoxCollider box)
                {
                    box.center = m.bounds.center;
                    box.size = m.bounds.size;
                    box.transform.localPosition = new Vector3(box.transform.localPosition.x, 2.197f, box.transform.localPosition.z);


                }
                else
                {
                    bool trigger = col.isTrigger;
                    PhysicsMaterial material = col.sharedMaterial;
                    Destroy(col);
                    var replacement = printed.AddComponent<BoxCollider>();
                    replacement.center = m.bounds.center;
                    replacement.size = m.bounds.size;
                    replacement.isTrigger = trigger;
                    replacement.sharedMaterial = material;
                    replacement.transform.localPosition = new Vector3(replacement.transform.localPosition.x, 2.197f, replacement.transform.localPosition.z);

                }
            }

            // hide any other parts of the stock model
            foreach (Renderer r in printed.GetComponentsInChildren<Renderer>())
                if (r.gameObject != filter.gameObject && (r is MeshRenderer || r is SkinnedMeshRenderer))
                    r.enabled = false;
        }

        // If the original model is a flat plate, lay the drawing flat on the same plane
        static Quaternion FlatAxisRotation(Vector3 s)
        {
            float[] a = { s.x, s.y, s.z };
            int thin = 0;
            for (int i = 1; i < 3; i++) if (a[i] < a[thin]) thin = i;
            float second = Mathf.Min(a[(thin + 1) % 3], a[(thin + 2) % 3]);
            if (a[thin] >= 0.5f * second) return Quaternion.identity;   // not clearly flat
            if (thin == 1) return Quaternion.Euler(90f, 0f, 0f);        // thin along Y: drawing faces up
            if (thin == 0) return Quaternion.Euler(0f, 90f, 0f);        // thin along X
            return Quaternion.identity;                                  // thin along Z: already right
        }

        // ---------------------------------------------------------------- preview (optional)

        void SpawnPreview()
        {
            if (DrawnMesh == null) return;
            DestroyPreview();

            Mesh mesh = Instantiate(DrawnMesh);
            // move the pivot to the middle of the drawing so it spins in place
            Vector3 c = mesh.bounds.center;
            var v = mesh.vertices;
            for (int i = 0; i < v.Length; i++) v[i] -= new Vector3(c.x, c.y, 0f);
            mesh.vertices = v;
            mesh.RecalculateBounds();

            Vector3 pos = Vector3.zero;
            Quaternion rot = Quaternion.identity;
            if (spawnPoint != null) { pos = spawnPoint.position; rot = spawnPoint.rotation; }
            else if (Camera.main != null)
            {
                Transform cam = Camera.main.transform;
                pos = cam.position + cam.forward * 2f;
                rot = Quaternion.LookRotation(cam.forward, cam.up);
            }

            previewModel = new GameObject("DrawnPreview");
            previewModel.transform.SetPositionAndRotation(pos, rot);
            previewModel.transform.localScale = Vector3.one * modelScale;
            previewModel.AddComponent<MeshFilter>().sharedMesh = mesh;

            Material mat = modelMaterial != null
                ? new Material(modelMaterial)
                : new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.color = modelColor;
            previewModel.AddComponent<MeshRenderer>().material = mat;
        }

        void DestroyPreview()
        {
            if (previewModel == null) return;
            var f = previewModel.GetComponent<MeshFilter>();
            if (f != null && f.sharedMesh != null) Destroy(f.sharedMesh);
            Destroy(previewModel);
            previewModel = null;
        }

        void DiscardMesh()
        {
            if (DrawnMesh != null) Destroy(DrawnMesh);
            DrawnMesh = null;
        }

        void Say(string message)
        {
            if (scoreText != null) scoreText.text = message;
            
        }

        // ---------------------------------------------------------------- trace shapes

        float EffectiveSize()
        {
            float s = Mathf.Min(size, 3.4f);
            if (pad != null)
            {
                Rect r = ((RectTransform)pad.transform).rect;
                if (r.width > 1f && r.height > 1f)
                    s = Mathf.Min(s, r.width / r.height * 4f * 0.85f);   // keep the shape inside a narrow pad
            }
            return s;
        }

        // x,y pairs in units of the shape size
        static List<Vector2> ShapePoints(float size, params float[] xy)
        {
            var list = new List<Vector2>();
            for (int i = 0; i + 1 < xy.Length; i += 2) list.Add(new Vector2(xy[i], xy[i + 1]) * size);
            return list;
        }

        List<Vector2> BuildTrace()
        {
            float size = EffectiveSize();
            var pts = new List<Vector2>();
            switch (shape)
            {
                case Shape.Circle:
                    for (int i = 0; i < 64; i++) pts.Add(Polar(i * 360f / 64f, size));
                    break;
                case Shape.Square:
                    float s = size * 0.8f;
                    pts.AddRange(new[] { new Vector2(-s, -s), new Vector2(s, -s), new Vector2(s, s), new Vector2(-s, s) });
                    break;
                case Shape.Triangle:
                    for (int i = 0; i < 3; i++) pts.Add(Polar(90f + i * 120f, size));
                    break;
                case Shape.Star:
                    for (int i = 0; i < 10; i++) pts.Add(Polar(90f + i * 36f, i % 2 == 0 ? size : size * 0.45f));
                    break;
                case Shape.Heart:
                    for (int i = 0; i < 64; i++)
                    {
                        float t = i * Mathf.PI * 2f / 64f;
                        float x = 16f * Mathf.Pow(Mathf.Sin(t), 3);
                        float y = 13f * Mathf.Cos(t) - 5f * Mathf.Cos(2 * t) - 2f * Mathf.Cos(3 * t) - Mathf.Cos(4 * t);
                        pts.Add(new Vector2(x, y) * size / 17f);
                    }
                    break;
                case Shape.Diamond:
                    pts.AddRange(ShapePoints(size, 0f, 1f, -0.7f, 0f, 0f, -1f, 0.7f, 0f));
                    break;
                case Shape.Hexagon:
                    for (int i = 0; i < 6; i++) pts.Add(Polar(i * 60f, size));
                    break;
                case Shape.Cross:
                    pts.AddRange(ShapePoints(size, -0.33f, 1f, 0.33f, 1f, 0.33f, 0.33f, 1f, 0.33f, 1f, -0.33f, 0.33f, -0.33f,
                        0.33f, -1f, -0.33f, -1f, -0.33f, -0.33f, -1f, -0.33f, -1f, 0.33f, -0.33f, 0.33f));
                    break;
                case Shape.Arrow:
                    pts.AddRange(ShapePoints(size, 0f, 1f, 0.9f, 0.1f, 0.35f, 0.1f, 0.35f, -1f, -0.35f, -1f, -0.35f, 0.1f, -0.9f, 0.1f));
                    break;
                case Shape.Lightning:
                    pts.AddRange(ShapePoints(size, 0.15f, 1f, -0.6f, -0.1f, -0.05f, -0.1f, -0.25f, -1f, 0.6f, 0.2f, 0.05f, 0.2f, 0.5f, 1f));
                    break;
                case Shape.Custom:
                    pts.AddRange(customPoints);
                    break;
            }
            if (shape != Shape.Custom && pts.Count > 0) pts.Add(pts[0]);   // close the outline
            return AddWaves(pts);
        }

        // Higher ranks get a wavy outline: points are pushed in and out from the centre
        List<Vector2> AddWaves(List<Vector2> pts)
        {
            float amount = Mathf.InverseLerp(wavesFrom, 1f, difficulty) * waveHeight;
            if (amount <= 0f || pts.Count < 2) return pts;

            float length = 0f;
            for (int i = 1; i < pts.Count; i++) length += Vector2.Distance(pts[i - 1], pts[i]);
            int waves = Mathf.Max(1, Mathf.RoundToInt(length / Mathf.Max(0.2f, waveLength)));

            var wavy = new List<Vector2>();
            float travelled = 0f;
            for (int i = 1; i < pts.Count; i++)
            {
                float segment = Vector2.Distance(pts[i - 1], pts[i]);
                int steps = Mathf.Max(1, Mathf.CeilToInt(segment / 0.05f));
                for (int j = 0; j < steps; j++)
                {
                    float f = j / (float)steps;
                    Vector2 p = Vector2.Lerp(pts[i - 1], pts[i], f);
                    float phase = (travelled + segment * f) / length * waves * Mathf.PI * 2f;
                    wavy.Add(p + p.normalized * (Mathf.Sin(phase) * amount));
                }
                travelled += segment;
            }
            wavy.Add(wavy[0]);
            return wavy;
        }

        static Vector2 Polar(float degrees, float r) =>
            new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad)) * r;
    }
}