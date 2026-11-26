
using System;

namespace NextSpaceColony.Generation
{
    public class NoiseGenerator
    {
        public float[,] GenerateHeightMap(
            int width,
            int height,
            int seed,
            int octaves = 5,
            float persistence = 0.5f,
            float scale = 100f)
        {
            ValidateParameters(width, height, octaves, persistence, scale);

            float[,] map = new float[width, height];

            (float[] offsetX, float[] offsetY) =
                GenerateOctaveOffsets(seed, octaves);

            float minHeight = float.MaxValue;
            float maxHeight = float.MinValue;

            float halfWidth = width / 2f;
            float halfHeight = height / 2f;

            // Generowanie mapy szumu.
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float amplitude = 1f;
                    float frequency = 1f;
                    float noiseHeight = 0f;

                    for (int i = 0; i < octaves; i++)
                    {
                        float sampleX =
                            (x - halfWidth) / scale * frequency + offsetX[i];

                        float sampleY =
                            (y - halfHeight) / scale * frequency + offsetY[i];

                        noiseHeight +=
                            GetValueNoise(sampleX, sampleY) * amplitude;

                        amplitude *= persistence;
                        frequency *= 2f;
                    }

                    map[x, y] = noiseHeight;

                    if (noiseHeight < minHeight)
                        minHeight = noiseHeight;

                    if (noiseHeight > maxHeight)
                        maxHeight = noiseHeight;
                }
            }

            Normalize(map, minHeight, maxHeight);

            return map;
        }

        private static (float[] X, float[] Y) GenerateOctaveOffsets(
            int seed,
            int octaves)
        {
            Random random = new Random(seed);

            float[] offsetX = new float[octaves];
            float[] offsetY = new float[octaves];

            for (int i = 0; i < octaves; i++)
            {
                offsetX[i] = random.Next(-100000, 100000);
                offsetY[i] = random.Next(-100000, 100000);
            }

            return (offsetX, offsetY);
        }

        private static void Normalize(
            float[,] map,
            float minValue,
            float maxValue)
        {
            int width = map.GetLength(0);
            int height = map.GetLength(1);

            float range = maxValue - minValue;

            // Zabezpieczenie przed dzieleniem przez zero.
            if (range <= 0f)
                return;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    map[x, y] = (map[x, y] - minValue) / range;
                }
            }
        }

        private static float GetValueNoise(float x, float y)
        {
            int x0 = (int)MathF.Floor(x);
            int y0 = (int)MathF.Floor(y);

            int x1 = x0 + 1;
            int y1 = y0 + 1;

            float sx = Smooth(x - x0);
            float sy = Smooth(y - y0);

            float n00 = RandomValue(x0, y0);
            float n10 = RandomValue(x1, y0);
            float n01 = RandomValue(x0, y1);
            float n11 = RandomValue(x1, y1);

            float top = Lerp(n00, n10, sx);
            float bottom = Lerp(n01, n11, sx);

            return Lerp(top, bottom, sy);
        }

        private static float RandomValue(int x, int y)
        {
            unchecked
            {
                int n = x + y * 57;
                n = (n << 13) ^ n;

                int value = (n * (n * n * 15731 + 789221)
                             + 1376312589) & 0x7fffffff;

                return 1f - value / 1073741824f;
            }
        }

        private static float Smooth(float value)
        {
            return value * value * (3f - 2f * value);
        }

        private static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * t;
        }

        private static void ValidateParameters(
            int width,
            int height,
            int octaves,
            float persistence,
            float scale)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));

            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            if (octaves <= 0)
                throw new ArgumentOutOfRangeException(nameof(octaves));

            if (!float.IsFinite(persistence) ||
                persistence < 0f ||
                persistence > 1f)
                throw new ArgumentOutOfRangeException(nameof(persistence));

            if (!float.IsFinite(scale) || scale <= 0f)
                throw new ArgumentOutOfRangeException(nameof(scale));
        }
    }
}
