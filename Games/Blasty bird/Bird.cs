
using FSCSharp;
using Raylib_cs;
using System.ComponentModel;
using System.Drawing;
using System.Numerics;

namespace Blasty_bird
{
    public class Bird : VisibleGameObject
    {
        #region Constructors
        public Bird(Vector2 location)
        {
           
            Location = location;
            var texture = Raylib.LoadTexture("Resources/bird-tiles.png.png");
            var frames = new List<Vector2>();
            for (int y = 22;y<= 85;y+= 63)
            {
                for (int x =16; x <= 217; x += 67)
                {
                    frames.Add(new Vector2(x, y));
                }
            }
            
            var size = new Vector2(40,63);
            Body = new AnimatedTilesSprite(texture, frames.ToArray(), size, 0.1f, 3f);
            Body.StartAnimation(true);
            Body.FlipHorizontally=true;
        }
        #endregion

        #region Methods
        public override void Draw(float delta)
        {
            Body.DrawAnimation(Location,delta);
        }

        public override void Update(float delta)
        {
            YVelo += 15;
            if (Game.KeyboardManager.IsKeyDown(KeyboardKey.Space))
            {
                YVelo = -500;
            }
            Location = Location.Move(Go.Down,YVelo*delta);
        }
        #endregion

        #region Properties
        Vector2 Location { get; set; }

        AnimatedTilesSprite Body { get; set; }

        float YVelo { get; set; }
        #endregion
    }
}
