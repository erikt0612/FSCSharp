
using FSCSharp;
using Raylib_cs;
using System.Numerics;

namespace Blasty_bird
{
    public class Bird : VisibleGameObject
    {
        #region Constructors
        public Bird(Vector2 location)
        {
            Location = location;
            var texture = Raylib.LoadTexture("Resources/Logo.png");
            Body = new Sprite(texture, 0.2f);
        }
        #endregion

        #region Methods
        public override void Draw(float delta)
        {
            Body.Draw(Location);
        }

        public override void Update(float delta)
        {
           
        }
        #endregion

        #region Properties
        Vector2 Location { get; set; }

        Sprite Body { get; set; }
        #endregion
    }
}
