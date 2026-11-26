
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using NextSpaceColony.Core;
using NextSpaceColony.Generation;
using NextSpaceColony.Rendering;

namespace NextSpaceColony
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private MapRenderer _mapRenderer;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);

            // Rozmiar okna gry
            _graphics.PreferredBackBufferWidth = 1600;
            _graphics.PreferredBackBufferHeight = 800;

            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // 1. Ustawienia planety
            MapSettings settings = new MapSettings();

            // 2. Generowanie wysokości terenu
            HeightMapGenerator heightGenerator =
                new HeightMapGenerator();

            float[,] heightMap =
                heightGenerator.Generate(settings);

            // 3. Generowanie kontynentów
            ContinentalGenerator continentalGenerator =
                new ContinentalGenerator();

            bool[,] landMap =
                continentalGenerator.Generate(settings);

            // 4. Generowanie rodzajów terenu
            TerrainGenerator terrainGenerator =
                new TerrainGenerator();

            var terrainMap =
                terrainGenerator.Generate(
                    heightMap,
                    landMap,
                    settings
                );

            // 5. Przygotowanie renderera
            _mapRenderer = new MapRenderer();

            _mapRenderer.Generate(
                GraphicsDevice,
                terrainMap
            );
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
                Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                Exit();
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // Wyświetlanie mapy
            _spriteBatch.Begin();

            _mapRenderer.Draw(
                _spriteBatch,
                Vector2.Zero,
                1.0f
            );

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        protected override void UnloadContent()
        {
            _mapRenderer?.Dispose();

            base.UnloadContent();
        }
    }
}
