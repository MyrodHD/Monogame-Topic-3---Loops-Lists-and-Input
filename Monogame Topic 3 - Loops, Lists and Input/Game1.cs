using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Monogame_Topic_3___Loops__Lists_and_Input
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        KeyboardState keyboardState;

        Rectangle window;
        Rectangle mowerRect;

        Texture2D grassTexture;
        Texture2D mowerTexture;

        SoundEffect mowerSound;
        SoundEffectInstance mowerSoundInstance;

        Vector2 mowerSpeed;

        List<Rectangle> grassTiles;

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            window = new Rectangle(0, 0, 600, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            mowerRect = new Rectangle(100, 100, 30, 30);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            mowerTexture = Content.Load<Texture2D>("Images/mower");
            grassTexture = Content.Load<Texture2D>("Images/long_grass");

            mowerSound = Content.Load<SoundEffect>("Sound_Effects/mower_sound");
            mowerSoundInstance = mowerSound.CreateInstance();
            mowerSoundInstance.IsLooped = true;
        }

        protected override void Update(GameTime gameTime)
        {

            keyboardState = Keyboard.GetState();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            mowerSpeed = Vector2.Zero;

            if (keyboardState.IsKeyDown(Keys.W))
                mowerSpeed.Y -= 1;
            if (keyboardState.IsKeyDown(Keys.S))
                mowerSpeed.Y += 1;
            if (keyboardState.IsKeyDown(Keys.A))
                mowerSpeed.X -= 1;
            if (keyboardState.IsKeyDown(Keys.D))
                mowerSpeed.X += 1;

            mowerRect.Offset(mowerSpeed);

            if (mowerSpeed == Vector2.Zero)
                mowerSoundInstance.Stop();
            else
                mowerSoundInstance.Play();

                base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            _spriteBatch.Draw(mowerTexture, mowerRect, Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
