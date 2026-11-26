
using System;
using System.Collections.Generic;
using System.Linq;

using NextSpaceColony.Core;
using NextSpaceColony.Models;

namespace NextSpaceColony.Generation
{
    public class TerrainGenerator
    {
        public TerrainTile[,] Generate(
            float[,] heightMap,
            bool[,] landMap,
            MapSettings settings)
        {
            settings.Validate();

            int width = settings.MapWidth;
            int height = settings.MapHeight;

            if (heightMap.GetLength(0) != width ||
                heightMap.GetLength(1) != height)
            {
                throw new ArgumentException(
                    "Wymiary heightMap nie zgadzają się z MapSettings.");
            }

            if (landMap.GetLength(0) != width ||
                landMap.GetLength(1) != height)
            {
                throw new ArgumentException(
                    "Wymiary landMap nie zgadzają się z MapSettings.");
            }

            int totalTiles = width * height;

            TerrainTile[,] terrainMap =
                new TerrainTile[width, height];

            List<(int X, int Y)> landTiles = new();

            // =====================================
            // 1. INICJALIZACJA MAPY
            // =====================================

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    terrainMap[x, y] = new TerrainTile
                    {
                        Elevation = heightMap[x, y],
                        Surface = SurfaceType.RockyGround,
                        Relief = ReliefType.Plains
                    };

                    if (landMap[x, y])
                    {
                        landTiles.Add((x, y));
                    }
                    else
                    {
                        terrainMap[x, y].Surface =
                            SurfaceType.Ocean;
                    }
                }
            }

            // 2. Mapa szumu odpowiedzialna za rozmieszczenie powierzchni
            Random seedRandom = SeedGenerator.CreateRandom(settings.Seed);

            int surfaceSeed = seedRandom.Next();

            NoiseGenerator noiseGenerator = new NoiseGenerator();

            float[,] surfaceNoise = noiseGenerator.GenerateHeightMap(
                width,
                height,
                surfaceSeed,
                octaves: 4,
                persistence: 0.5f,
                scale: 220f
            );

            // =====================================
            // 3. ŚNIEG I LÓD
            // =====================================

            int landCount = landTiles.Count;

            int snowIceCount = GetCount(
                landCount,
                settings.SnowAndIcePercent);

            // Najbliżej biegunów
            landTiles = landTiles
                .OrderByDescending(tile =>
                    Math.Abs(tile.Y - (height - 1) / 2f))
                .ToList();

            int snowCount = (snowIceCount + 1) / 2;
            int iceCount = snowIceCount - snowCount;

            for (int i = 0; i < snowCount; i++)
            {
                var tile = landTiles[i];

                terrainMap[tile.X, tile.Y].Surface =
                    SurfaceType.Snow;
            }

            for (int i = snowCount;
                 i < snowCount + iceCount;
                 i++)
            {
                var tile = landTiles[i];

                terrainMap[tile.X, tile.Y].Surface =
                    SurfaceType.Ice;
            }

            // Usuwamy pola zajęte przez śnieg i lód
            landTiles = landTiles
                .Skip(snowIceCount)
                .ToList();

            // 4. Sortowanie lądu według mapy szumu
            // Dzięki temu powierzchnie tworzą większe, naturalne obszary.
            landTiles = landTiles
                .OrderBy(tile => surfaceNoise[tile.X, tile.Y])
                .ToList();

            // =====================================
            // 5. RODZAJE POWIERZCHNI
            // =====================================

            int sandCount = GetCount(
                landCount,
                settings.SandPercent);

            int desertCount = GetCount(
                landCount,
                settings.DesertPercent);

            int rockyCount = GetCount(
                landCount,
                settings.RockyGroundPercent);

            int index = 0;

            AssignSurface(
                terrainMap,
                landTiles,
                ref index,
                sandCount,
                SurfaceType.BeachSand);

            AssignSurface(
                terrainMap,
                landTiles,
                ref index,
                desertCount,
                SurfaceType.Desert);

            AssignSurface(
                terrainMap,
                landTiles,
                ref index,
                rockyCount,
                SurfaceType.RockyGround);

            // Pozostałe pola zostają równinami
            while (index < landTiles.Count)
            {
                var tile = landTiles[index];

                terrainMap[tile.X, tile.Y].Relief =
                    ReliefType.Plains;

                index++;
            }

            return terrainMap;
        }

        // =====================================
        // METODY POMOCNICZE
        // =====================================

        private static int GetCount(
            int total,
            float percent)
        {
            return (int)Math.Round(
                total * percent / 100f,
                MidpointRounding.AwayFromZero);
        }

        private static void AssignSurface(
            TerrainTile[,] map,
            List<(int X, int Y)> tiles,
            ref int index,
            int count,
            SurfaceType surface)
        {
            for (int i = 0; i < count; i++)
            {
                var tile = tiles[index];

                map[tile.X, tile.Y].Surface = surface;

                index++;
            }
        }
    }
}
