using BlastyBird;
using FSCSharp;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Blasty_bird
{
    internal class BlastyBirdGame : Game<BlastyBirdGame>
    {
        public BlastyBirdGame() : base("blasty bird",1200, 600, Color.SkyBlue)
        {
            Player = new Bird(new Vector2(WindowWidth/10 ,WindowHeight/2));
            Player.Priority = 100;
            GameObjects.Add(Player);

            Ground = new Ground();
            Ground.Priority = 200;
            GameObjects.Add(Ground);
        }
        public Bird Player { get; set; }

        public Ground Ground { get; set; }
    }
}
