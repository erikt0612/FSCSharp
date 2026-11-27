using FSCSharp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using System.Numerics;
namespace hitbox_test
{
    public class HitboxTestGame:Game<HitboxTestGame>
    {
        public HitboxTestGame():base("", 1200, 600, Raylib_cs.Color.Blue) 
        {

            GameObjects.Add(Player);

        }

        public Player Player { get; set; } = new Player(new Vector2(0, 0));
        public Hitbox test {  get; set; } = new Hitbox(new Vector2(1200/3, 600/3), new Vector2(2*(1200/3), 2*(600/3)));
       
    }
}
