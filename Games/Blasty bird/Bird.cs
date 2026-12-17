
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

            var deadTexture = Raylib.LoadTexture("Resources/bird-tiles.png.png");
            
            for (int y = 22;y<= 85;y+= 63)
            {
                for (int x =16; x <= 217; x += 67)
                {
                    frames.Add(new Vector2(x, y));
                }
            }
            
            var size = new Vector2(40,63);
            Body = new AnimatedTilesSprite(texture, frames.ToArray(), size, 0.1f, 3f);
            DeadDude = new Sprite(deadTexture);
            Body.StartAnimation(true);
            Body.FlipHorizontally=true;
        }
        #endregion

        #region Methods
        public override void Draw(float delta)
        {
            if (!IsDead)
            {
                Body.DrawAnimation(Location, delta);
            }
            else
            {;
                DeadDude.Draw(Location);
            }
        }

        public override void Update(float delta)
        {
            //if (!IsDead)
            {
                YVelo += 15;
            }
            //else
            //{
            //    YVelo = 0;
            //}

            if (!Game.KeyboardManager.IsKeyPressed(KeyboardKey.Space))
            {
                YVelo = -500;
            }
            
            Location = Location.Move(Go.Down,YVelo*delta);

            if (YVelo > 0)
            {
                if (!(BlastyBirdGame.Current.SoundsCache.ContainsKey("Resources/screaming.mp3") && Raylib.IsSoundPlaying(BlastyBirdGame.Current.SoundsCache["Resources/screaming.mp3"])))
                {
                    BlastyBirdGame.Current.PlaySound("Resources/screaming.mp3");
                }
            }
            else
            {
                if (BlastyBirdGame.Current.SoundsCache.ContainsKey("Resources/screaming.mp3"))
                {
                    Raylib.StopSound(BlastyBirdGame.Current.SoundsCache["Resources/screaming.mp3"]);
                }
            }
            
            if(Location.Y > BlastyBirdGame.Current.Ground.GroundY)
            {
                if (!IsDead)
                {
                    IsDead = true;
                    Raylib.StopSound(BlastyBirdGame.Current.SoundsCache["Resources/screaming.mp3"]);
                    BlastyBirdGame.Current.PlaySound("Resources/taco-bell-boosted.mp3");
                    throw new GameOverException("UR BUTT",1f);
                  
                 
                }
            }
        }
        #endregion

        #region Properties
        Vector2 Location { get; set; }

        AnimatedTilesSprite Body { get; set; }

        Sprite DeadDude { get; set; }

        float YVelo { get; set; }

        bool IsDead {  get; set; }
        #endregion
    }
}
