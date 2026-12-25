using System.Collections.Generic;
using UnityEngine;

namespace VampireStudios.Player
{
    public static class DrawingMeshBuilder
    {
        // Closed drawing -> solid extruded shape. Open drawing -> thick 3D stroke.
        public static Mesh Build(List<List<Vector2>> strokes, float depth, float strokeWidth, float closeGap)
        {
            var verts = new List<Vector3>();
            var tris = new List<int>();

            foreach (var stroke in strokes)
            {
                var pts = ShapeMatcher.Resample(stroke, 0.12f);
                if (pts.Count < 2) continue;

                bool closed = pts.Count > 3 && Vector2.Distance(pts[0], pts[pts.Count - 1]) <= closeGap;
                if (closed)
                {
                    var poly = RemoveSelfIntersections(new List<Vector2>(pts));
                    if (Area(poly) < 0f) poly.Reverse();          // make counter-clockwise
                    var cap = Triangulate(poly);
                    if (cap != null)
                    {
                        Extrude(poly, cap, depth, verts, tris);
                        continue;
                    }
                }
                Ribbon(pts, strokeWidth, depth, verts, tris);
            }

            var mesh = new Mesh();
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        static void Ribbon(List<Vector2> pts, float width, float depth, List<Vector3> verts, List<int> tris)
        {
            float h = width * 0.5f;
            for (int i = 1; i < pts.Count; i++)
            {
                Vector2 dir = (pts[i] - pts[i - 1]).normalized;
                Vector2 n = new Vector2(-dir.y, dir.x) * h;
                Vector2 a = pts[i - 1] - dir * h * 0.5f, b = pts[i] + dir * h * 0.5f;
                var quad = new List<Vector2> { a - n, b - n, b + n, a + n };
                Extrude(quad, new List<int> { 0, 1, 2, 0, 2, 3 }, depth, verts, tris);
            }
        }

        static void Extrude(List<Vector2> poly, List<int> cap, float depth, List<Vector3> verts, List<int> tris)
        {
            float h = depth * 0.5f;
            int n = poly.Count;

            int front = verts.Count;
            foreach (var p in poly) verts.Add(new Vector3(p.x, p.y, -h));
            int back = verts.Count;
            foreach (var p in poly) verts.Add(new Vector3(p.x, p.y, h));

            for (int i = 0; i < cap.Count; i += 3)
            {
                tris.Add(front + cap[i]); tris.Add(front + cap[i + 2]); tris.Add(front + cap[i + 1]);
                tris.Add(back + cap[i]); tris.Add(back + cap[i + 1]); tris.Add(back + cap[i + 2]);
            }

            for (int i = 0; i < n; i++)
            {
                Vector2 a = poly[i], b = poly[(i + 1) % n];
                int s = verts.Count;
                verts.Add(new Vector3(a.x, a.y, -h));
                verts.Add(new Vector3(b.x, b.y, -h));
                verts.Add(new Vector3(a.x, a.y, h));
                verts.Add(new Vector3(b.x, b.y, h));
                tris.Add(s); tris.Add(s + 1); tris.Add(s + 2);
                tris.Add(s + 1); tris.Add(s + 3); tris.Add(s + 2);
            }
        }

        // Hand-drawn outlines often cross themselves. Keep only the biggest loop.
        static List<Vector2> RemoveSelfIntersections(List<Vector2> p)
        {
            bool found = true;
            while (found)
            {
                found = false;
                int n = p.Count;
                for (int i = 0; i < n && !found; i++)
                    for (int j = i + 2; j < n && !found; j++)
                    {
                        if (i == 0 && j == n - 1) continue;
                        if (!Intersect(p[i], p[i + 1], p[j], p[(j + 1) % n], out Vector2 x)) continue;

                        var inner = new List<Vector2> { x };
                        for (int k = i + 1; k <= j; k++) inner.Add(p[k]);
                        var outer = new List<Vector2> { x };
                        for (int k = j + 1; k < n; k++) outer.Add(p[k]);
                        for (int k = 0; k <= i; k++) outer.Add(p[k]);

                        p = Mathf.Abs(Area(inner)) > Mathf.Abs(Area(outer)) ? inner : outer;
                        found = true;
                    }
            }
            return p;
        }

        static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        static bool Intersect(Vector2 a, Vector2 b, Vector2 c, Vector2 d, out Vector2 x)
        {
            x = default;
            Vector2 r = b - a, s = d - c;
            float den = Cross(r, s);
            if (Mathf.Abs(den) < 1e-8f) return false;
            float t = Cross(c - a, s) / den, u = Cross(c - a, r) / den;
            if (t <= 0f || t >= 1f || u <= 0f || u >= 1f) return false;
            x = a + r * t;
            return true;
        }

        static float Area(List<Vector2> p)
        {
            float a = 0f;
            for (int i = 0; i < p.Count; i++) a += Cross(p[i], p[(i + 1) % p.Count]);
            return a * 0.5f;
        }

        // Ear clipping. Returns null if the outline can't be triangulated.
        static List<int> Triangulate(List<Vector2> p)
        {
            if (p.Count < 3) return null;
            var idx = new List<int>();
            for (int i = 0; i < p.Count; i++) idx.Add(i);
            var result = new List<int>();

            while (idx.Count > 3)
            {
                bool clipped = false;
                for (int i = 0; i < idx.Count; i++)
                {
                    int ia = idx[(i + idx.Count - 1) % idx.Count], ib = idx[i], ic = idx[(i + 1) % idx.Count];
                    Vector2 a = p[ia], b = p[ib], c = p[ic];
                    float turn = Cross(b - a, c - b);

                    if (Mathf.Abs(turn) < 1e-7f) { idx.RemoveAt(i); clipped = true; break; }
                    if (turn < 0f) continue;

                    bool blocked = false;
                    foreach (int k in idx)
                    {
                        if (k == ia || k == ib || k == ic) continue;
                        Vector2 q = p[k];
                        if (Cross(b - a, q - a) >= 0f && Cross(c - b, q - b) >= 0f && Cross(a - c, q - c) >= 0f)
                        { blocked = true; break; }
                    }
                    if (blocked) continue;

                    result.Add(ia); result.Add(ib); result.Add(ic);
                    idx.RemoveAt(i);
                    clipped = true;
                    break;
                }
                if (!clipped) return null;
            }
            result.Add(idx[0]); result.Add(idx[1]); result.Add(idx[2]);
            return result;
        }
    }
}