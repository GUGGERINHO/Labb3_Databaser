using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Labb3_Databaser
{
    public class Snake : Enemy
    {
        public Snake(Position position)
        {
            Name = "Snake";
            HealthPoints = 25;
            ElementSymbol = 's';
            Color = ConsoleColor.Green;
            Position = position;
            AttackDice = new Dice(3, 4, 2);
            DefenceDice = new Dice(1, 8, 5);
        }
        public override Position Updater(Player player)
        {
            if (Position.DistanceTo(player.Position) < 3)
            {
                int dx = (Position.X - player.Position.X);
                int dy = (Position.Y - player.Position.Y);

                if (dx != 0)
                {
                    int moveX = Math.Clamp(dx, -1, 1);
                    return Position + new Position(moveX, 0);
                }
                else if (dy != 0)
                {
                    int moveY = Math.Clamp(dy, -1, 1);
                    return Position + new Position(0, moveY);
                }
            }
            return Position;
        }
    }
}
