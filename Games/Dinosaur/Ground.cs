using FSCSharp;
using Raylib_cs;
using System.Numerics;

namespace Dinosaur;

public class Ground : VisibleGameObject
{
    #region Constructors
    public Ground()
    {
        GroundY = (int)MathF.Round(DinosaurGame.Current.WindowHeight * 0.80f);
        GroundHitbox = new Hitbox(new Vector2(0, GroundY), new Vector2(DinosaurGame.Current.WindowWidth, GroundY),Vector2.Zero);
    }
    #endregion
    
    #region Overrides
    public override void Update(float delta)
    {
        //do nothing
    }
    public override void Draw(float delta)
    {
        Raylib.DrawRectangle(0, GroundY, DinosaurGame.Current.WindowWidth, (int)(DinosaurGame.Current.WindowHeight * 0.2f), Color.DarkGreen);
        //Raylib.DrawRectangle((int)(GroundHitbox.Pos.X), (int)(GroundHitbox.Pos.Y), (int)( GroundHitbox.BottomCorner.X - GroundHitbox.Pos.X), (int)(GroundHitbox.BottomCorner.X - GroundHitbox.Pos.X),Color.Black);
    }
    #endregion

    #region Properties
    public int GroundY { get; }

    public Hitbox GroundHitbox { get; set; }
    #endregion
}