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

        float rotation = 0f;
        float idleVolume = 0.5f;
        float movingVolume = 1.0f;

        List<Rectangle> grassTiles;

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            window = new Rectangle(0, 0, 600, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            mowerRect = new Rectangle(100, 100, 35, 35);

            grassTiles = new List<Rectangle>();
            for (int x = 0; x < window.Width; x += 5)
                for (int y = 0; y < window.Height; y += 5)
                    grassTiles.Add(new Rectangle(x, y, 10, 10));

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
            {
                mowerSpeed.Y -= 1;
                rotation = 3f * MathHelper.PiOver2;
            }  
            if (keyboardState.IsKeyDown(Keys.S))
            {
                mowerSpeed.Y += 1;
                rotation = MathHelper.PiOver2;
            }  
            if (keyboardState.IsKeyDown(Keys.A))
            {
                mowerSpeed.X -= 1;
                rotation = MathHelper.Pi;
            } 
            if (keyboardState.IsKeyDown(Keys.D))
            {
                mowerSpeed.X += 1;
                rotation = 0f;
            }

            mowerRect.Offset(mowerSpeed);

            if (mowerSpeed == Vector2.Zero)
            {
                mowerSoundInstance.Play();
                mowerSoundInstance.Volume = idleVolume;
            }
            else if (mowerSpeed != Vector2.Zero)
            {
                mowerSoundInstance.Play();
                mowerSoundInstance.Volume = movingVolume;
            }
                

            if (mowerRect.X > window.Width)
                mowerRect.X = -mowerRect.Width;
            else if (mowerRect.X + mowerRect.Width < 0)
                mowerRect.X = window.Width;

            if (mowerRect.Y > window.Height)
                mowerRect.Y = -mowerRect.Height;
            else if (mowerRect.Y + mowerRect.Height < 0)
                mowerRect.Y = window.Height;

            for (int i = 0; i < grassTiles.Count; i++)
                if (mowerRect.Contains(grassTiles[i]))
                {
                    grassTiles.RemoveAt(i);
                    i--;
                }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            foreach (Rectangle grass in grassTiles)
                _spriteBatch.Draw(grassTexture, grass, Color.White);

            _spriteBatch.Draw(mowerTexture, mowerRect, null, Color.White, rotation, new Vector2(mowerTexture.Width / 2, mowerTexture.Height / 2), SpriteEffects.None, 1f);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
