
using NextSpaceColony.Core;

namespace NextSpaceColony.Generation
{
    public class HeightMapGenerator
    {
        private readonly NoiseGenerator _noiseGenerator;

        public HeightMapGenerator()
        {
            _noiseGenerator = new NoiseGenerator();
        }

        public float[,] Generate(MapSettings settings)
        {
            int seed = SeedGenerator.GetSeedValue(settings.Seed);

            float[,] heightMap = _noiseGenerator.GenerateHeightMap(
                settings.MapWidth,
                settings.MapHeight,
                seed,
                octaves: 5,
                persistence: 0.5f,
                scale: 100f
            );

            return heightMap;
        }
    }
}
