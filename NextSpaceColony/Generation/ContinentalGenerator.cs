
using System;
using System.Linq;

using NextSpaceColony.Core;

namespace NextSpaceColony.Generation
{
    public class ContinentalGenerator
    {
        private readonly NoiseGenerator _noiseGenerator;

        public ContinentalGenerator()
        {
            _noiseGenerator = new NoiseGenerator();
        }

        public bool[,] Generate(MapSettings settings)
        {
            settings.Validate();

            int width = settings.MapWidth;
            int height = settings.MapHeight;

            int totalTiles = width * height;

            // Osobny seed dla rozmieszczenia kontynentów
            int seed = SeedGenerator.GetSeedValue(settings.Seed)
                       ^ unchecked((int)0x9E3779B9);

            // Generowanie dużych formacji geograficznych
            float[,] continentalNoise =
                _noiseGenerator.GenerateHeightMap(
                    width,
                    height,
                    seed,
                    octaves: 3,
                    persistence: 0.55f,
                    scale: 180f
                );

            // Liczba pól zajmowanych przez ocean
            int oceanCount = (int)Math.Round(
                totalTiles * settings.OceanPercent / 100f,
                MidpointRounding.AwayFromZero
            );

            // Przygotowanie mapy kontynentów
            bool[,] landMap = new bool[width, height];

            // Sortowanie pól według wartości szumu
            var tiles = Enumerable
                .Range(0, totalTiles)
                .Select(index => (
                    X: index % width,
                    Y: index / width
                ))
                .OrderBy(tile =>
                    continentalNoise[tile.X, tile.Y])
                .ToList();

            // Najniższe wartości zostają oceanem.
            // Pozostałe pola tworzą ląd.
            for (int i = oceanCount; i < tiles.Count; i++)
            {
                var tile = tiles[i];

                landMap[tile.X, tile.Y] = true;
            }

            return landMap;
        }
    }
}
