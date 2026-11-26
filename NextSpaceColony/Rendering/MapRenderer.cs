
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NextSpaceColony.Models;

namespace NextSpaceColony.Rendering
{
    public class MapRenderer
    {
        private Texture2D? _mapTexture;

        public void Generate(GraphicsDevice graphicsDevice, TerrainTile[,] map)
        {
            int width = map.GetLength(0);
            int height = map.GetLength(1);

            // Przygotowanie tablicy pikseli
            Color[] pixels = new Color[width * height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    TerrainTile tile = map[x, y];

                    pixels[y * width + x] = GetTerrainColor(tile);
                }
            }

            // Usunięcie poprzedniej tekstury
            _mapTexture?.Dispose();

            // Utworzenie nowej tekstury
            _mapTexture = new Texture2D(
                graphicsDevice,
                width,
                height
            );

            _mapTexture.SetData(pixels);
        }


        private Color GetTerrainColor(TerrainTile tile)
        {
            // Wody i materiały powierzchni
            switch (tile.Surface)
            {
                case SurfaceType.Ocean:
                    return TerrainColors.Ocean;

                case SurfaceType.Lake:
                case SurfaceType.River:
                    return TerrainColors.FreshWater;

                case SurfaceType.BeachSand:
                    return TerrainColors.Sand;

                case SurfaceType.Desert:
                    return TerrainColors.Desert;

                case SurfaceType.Snow:
                    return TerrainColors.Snow;

                case SurfaceType.Ice:
                    return TerrainColors.Ice;
            }

            // Ukształtowanie lądu
            switch (tile.Relief)
            {
                case ReliefType.Mountains:
                    return TerrainColors.Mountains;

                case ReliefType.Hills:
                    return TerrainColors.Hills;

                case ReliefType.Plains:
                    return TerrainColors.RockyGround;
            }

            return TerrainColors.RockyGround;
        }


        public void Draw(
            SpriteBatch spriteBatch,
            Vector2 position,
            float scale = 1.0f)
        {
            if (_mapTexture == null)
                return;

            spriteBatch.Draw(
                _mapTexture,
                position,
                null,
                Color.White,
                0f,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0f
            );
        }

        public void Dispose()
        {
            _mapTexture?.Dispose();
            _mapTexture = null;
        }
    }
}
