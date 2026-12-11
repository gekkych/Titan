using System.Collections.Generic;
using UnityEngine;

namespace Code.Battle.DrawSystem
{
    public class StrokeResampler
    {
        //RETURNS UNORDERED LIST OF POINTS
        public void Resample(List<Vector2> polyline, List<Vector2> resultBuffer, int n)
        {
            if (n <= 0 || polyline == null || polyline.Count == 0) return;

            resultBuffer.Clear();
            var count = polyline.Count;

            if (n == 1 || count == 1)
            {
                for (int i = 0; i < n; ++i)
                {
                    resultBuffer.Add(polyline[0]);
                }
                return;
            }
            var cum = new float[count];
            var rcum = new float[count];

            for (int i = 1; i <= count - 1; ++i)
            {
                cum[i] = cum[i - 1] + Vector2.Distance(polyline[i - 1], polyline[i]);
            }

            for (int i = count - 2; i >= 0; --i)
            {
                rcum[i] = rcum[i + 1] + Vector2.Distance(polyline[i + 1], polyline[i]);
            }

            float L = cum[count - 1];
            resultBuffer.Add(polyline[0]);
            resultBuffer.Add(polyline[count - 1]);

            float step = L / (n - 1);
            int kL = 0;
            int kR = count - 1;

            for (int j = 1; j < n - 1 - j; ++j)
            {
                float s = j * step;
                resultBuffer.Add(SampleFromStart(polyline, cum, s, ref kL));
                resultBuffer.Add(SampleFromEnd(polyline, rcum, s, ref kR));
            }

            if (n % 2 == 1) resultBuffer.Add(SampleFromStart(polyline, cum, L * 0.5f, ref kL));
        }

        static Vector2 SampleFromStart(List<Vector2> p, float[] cum, float s, ref int k)
        {
            int last = p.Count - 1;
            while (k < last - 1 && cum[k + 1] < s) k++;

            float len = cum[k + 1] - cum[k];
            float t = len > 0f ? Mathf.Clamp01((s - cum[k]) / len) : 0f;
            return Vector2.Lerp(p[k], p[k + 1], t);
        }

        static Vector2 SampleFromEnd(List<Vector2> p, float[] rcum, float s, ref int k)
        {
            while (k > 1 && rcum[k - 1] < s) k--;
            float len = rcum[k - 1] - rcum[k];
            float t = len > 0f ? Mathf.Clamp01((s - rcum[k]) / len) : 0f;
            return Vector2.Lerp(p[k], p[k - 1], t);
        }
    }
}