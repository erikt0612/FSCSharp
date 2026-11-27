using FSCSharp;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Raylib_cs;

namespace hitbox_test
{
    public class Player : VisibleGameObject
    {
        public Player(Vector2 location)
        {
            Location = location;
            PlayerHitbox = new Hitbox(new Vector2(-10, -10), new Vector2(10,10));
        }

        public override void Draw(float delta)
        {
            Raylib.DrawCircleV(Location,12,Color.Black);
            Raylib.DrawRectangleV(Location+PlayerHitbox.Pos, new Vector2(Math.Abs(PlayerHitbox.Pos.X-PlayerHitbox.BottomCorner.X), Math.Abs(PlayerHitbox.Pos.Y - PlayerHitbox.BottomCorner.Y)),Color.Red);
            Raylib.DrawRectangleV(HitboxTestGame.Current.test.Pos, new Vector2(Math.Abs(HitboxTestGame.Current.test.Pos.X - HitboxTestGame.Current.test.BottomCorner.X), Math.Abs(HitboxTestGame.Current.test.Pos.Y - HitboxTestGame.Current.test.BottomCorner.Y)), Color.Red);
            if (PlayerHitbox.IsColliding(HitboxTestGame.Current.test, Location, Vector2.Zero))
            {
                Raylib.DrawText("HIT", 600, 300, 1, Color.Black);
            }
        }

        public override void Update(float delta)
        {
            if (Game.KeyboardManager.IsKeyDown(KeyboardKey.D))
            {
                Location = Location with { X = Location.X + 10 };
            }
            if (Game.KeyboardManager.IsKeyDown(KeyboardKey.A))
            {
                Location = Location with { X = Location.X - 10 };
            }
            if (Game.KeyboardManager.IsKeyDown(KeyboardKey.S))
            {
                Location = Location with { Y = Location.Y + 10 };
            }
            if (Game.KeyboardManager.IsKeyDown(KeyboardKey.W))
            {
                Location = Location with { Y = Location.Y - 10 };
            }
            
        }

        public Hitbox PlayerHitbox { get; set; }
        public Vector2 Location { get; set; }
    }
}
