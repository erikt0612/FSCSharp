using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace FSCSharp
{
    public class Hitbox : VisibleGameObject
    {
        #region Constructors
        public Hitbox(Vector2 pos, Vector2 bottomCorner,Vector2 location) : base()
        {
            Location=location;
            Pos = pos;
            BottomCorner = bottomCorner;
        }

       
        #endregion

        #region Methods
        public override void Update(float delta)
        {
            TempPos = Pos + Location;
            TempBottomCorner = BottomCorner + Location;
        }
        public bool IsColliding(Hitbox other)
        {
            int thisBottomLine = (int)(this.TempBottomCorner.Y);
            int thisTopLine = (int)(this.TempPos.Y);
            int thisLeftLine = (int)(this.TempPos.X);
            int thisRightLine = (int)(this.TempBottomCorner.X);
            int otherBottomLine = (int)(other.TempBottomCorner.Y);
            int otherTopLine = (int)(other.TempPos.Y);
            int otherLeftLine = (int)(other.TempPos.X);
            int otherRightLine = (int)(other.TempBottomCorner.X);

            if (thisBottomLine > otherTopLine && thisBottomLine < otherBottomLine)
            {
                if (thisLeftLine > otherLeftLine && thisLeftLine < otherRightLine)
                {
                    return true;
                }
            }
            return false;
        }

        public override void Draw(float delta)
        {
            Raylib.DrawRectangle((int)(TempPos.X), (int)(TempPos.Y), (int)(TempBottomCorner.X - TempPos.X), (int)(TempBottomCorner.Y - TempPos.Y), Color.Black);
        }


        #endregion

        #region Properties
        public Vector2 Pos { get; set; }

        public Vector2 BottomCorner { get; set; }

        public Vector2 TempPos { get; set; }=Vector2.Zero;

        public Vector2 TempBottomCorner { get; set; }= Vector2.Zero;

        public Vector2 Location {  get; set; }
        #endregion
    }
}
