using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace BoostSquareMonoGame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Texture2D square;
        private Vector2 position;
        private Vector2 direction;
        private float speed = 400f;
        private float boostSpeed = 1000f;
        private bool isBoosting = false;
        private Vector2 boostDirection;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // 💡 Nastavení rozlišení (tady to funguje jistě)
            _graphics.PreferredBackBufferWidth = 1920;   // šířka
            _graphics.PreferredBackBufferHeight = 1080;   // výška
            _graphics.IsFullScreen = true;              // true = fullscreen
            _graphics.ApplyChanges();

            position = new Vector2(930, 510);
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            square = new Texture2D(GraphicsDevice, 1, 1);
            square.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState key = Keyboard.GetState();
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (key.IsKeyDown(Keys.Escape))
                Exit();

            if (!isBoosting)
            {
                direction = Vector2.Zero;

                if (key.IsKeyDown(Keys.W)) direction.Y = -1;
                if (key.IsKeyDown(Keys.S)) direction.Y = 1;
                if (key.IsKeyDown(Keys.A)) direction.X = -1;
                if (key.IsKeyDown(Keys.D)) direction.X = 1;

                if (direction != Vector2.Zero)
                    direction.Normalize();

                position += direction * speed * dt;
            }

            if (key.IsKeyDown(Keys.LeftShift) || key.IsKeyDown(Keys.RightShift))
            {
                if (!isBoosting && direction != Vector2.Zero)
                {
                    isBoosting = true;
                    boostDirection = direction;
                }
            }
            else
            {
                isBoosting = false;
            }

            if (isBoosting)
            {
                position += boostDirection * boostSpeed * dt;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Purple);
            _spriteBatch.Begin();
            _spriteBatch.Draw(square, new Rectangle((int)position.X, (int)position.Y, 50, 50), Color.Black);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }

    public static class Program
    {
        [STAThread]
        static void Main()
        {
            using (var game = new Game1())
                game.Run();
        }
    }
}
