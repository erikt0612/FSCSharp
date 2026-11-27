using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Text;

namespace FSCSharp
{
    public class Hitbox
    {

       
    
    #region Constructors
        public Hitbox(Vector2 pos, Vector2 bottomCorner) 
        {
            
            Pos = pos;
            BottomCorner = bottomCorner;
        }

       
        #endregion

        #region Methods
      
        public bool IsColliding(Hitbox other, Vector2 thisLocation, Vector2 otherLocation)
        {
            this.TempPos = this.Pos + thisLocation;
            this.TempBottomCorner = this.BottomCorner + thisLocation;

            other.TempPos = other.Pos + otherLocation;
            other.TempBottomCorner = other.BottomCorner + otherLocation;

            int myY1 = (int)(this.TempBottomCorner.Y);
            int myY0 = (int)(this.TempPos.Y);
            int myX0 = (int)(this.TempPos.X);
            int myX1 = (int)(this.TempBottomCorner.X);
            int otherY1 = (int)(other.TempBottomCorner.Y);
            int otherY0 = (int)(other.TempPos.Y);
            int otherX0 = (int)(other.TempPos.X);
            int otherX1 = (int)(other.TempBottomCorner.X);

            
            var xIntersect = false;
            if (otherX0 <= myX1 && myX1 <= otherX1) xIntersect = true;
            if (otherX0 <= myX0 && myX0 <= otherX1) xIntersect = true;
            if (myX1 <= otherX0 && otherX0 <= myX0) xIntersect = true;
            if (myX1 <= otherX1 && otherX1 <= myX0) xIntersect = true;

            var yIntersect = false;
            if (otherY0 <= myY0 && myY0 <= otherY1) yIntersect = true;
            if (otherY0 <= myY1 && myY1 <= otherY1) yIntersect = true;
            if (myY0 <= otherY0 && otherY0 <= myY1) yIntersect = true;
            if (myY0 <= otherY1 && otherY1 <= myY1) yIntersect = true;

            return xIntersect && yIntersect;
        }

       


        #endregion

        #region Properties
        public Vector2 Pos { get; set; }

        public Vector2 BottomCorner { get; set; }

        public Vector2 TempPos { get; set; }=Vector2.Zero;

        public Vector2 TempBottomCorner { get; set; }= Vector2.Zero;

        
        #endregion
    }
}
