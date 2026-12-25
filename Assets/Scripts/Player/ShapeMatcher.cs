using System.Collections.Generic;
using UnityEngine;

namespace VampireStudios.Player
{
    public static class ShapeMatcher
    {
        // Evenly spaced points along a polyline, so drawing speed doesn't affect the score.
        public static List<Vector2> Resample(List<Vector2> pts, float spacing)
        {
            var result = new List<Vector2>();
            if (pts.Count == 0) return result;
            result.Add(pts[0]);
            float carried = 0f;
            for (int i = 1; i < pts.Count; i++)
            {
                Vector2 a = pts[i - 1], b = pts[i];
                float length = Vector2.Distance(a, b);
                float d = spacing - carried;
                while (d <= length)
                {
                    result.Add(Vector2.Lerp(a, b, d / length));
                    d += spacing;
                }
                carried = length - (d - spacing);
            }
            return result;
        }

        // Returns 0-100.
        // coverage = how much of the trace the player drew over
        // accuracy = how much of the player's drawing stayed on the trace
        public static float Score(List<Vector2> trace, List<List<Vector2>> strokes,
                                  float tolerance, float maxError,
                                  out float coverage, out float accuracy)
        {
            var t = Resample(trace, 0.1f);
            var d = new List<Vector2>();
            foreach (var s in strokes) d.AddRange(Resample(s, 0.1f));

            coverage = accuracy = 0f;
            if (t.Count == 0 || d.Count == 0) return 0f;

            coverage = Closeness(t, d, tolerance, maxError);
            accuracy = Closeness(d, t, tolerance, maxError);
            float sum = coverage + accuracy;
            float result = sum > 0f ? 2f * coverage * accuracy / sum : 0f;

            coverage *= 100f;
            accuracy *= 100f;
            return result * 100f;
        }

        static float Closeness(List<Vector2> from, List<Vector2> to, float tolerance, float maxError)
        {
            float total = 0f;
            foreach (var p in from)
            {
                float best = float.MaxValue;
                foreach (var q in to) best = Mathf.Min(best, (p - q).sqrMagnitude);
                // 1 inside tolerance, fading to 0 at maxError
                total += Mathf.InverseLerp(maxError, tolerance, Mathf.Sqrt(best));
            }
            return total / from.Count;
        }
    }
}