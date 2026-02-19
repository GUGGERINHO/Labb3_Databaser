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
    public class Rat : Enemy
    {
        public Rat(Position position)
        {
            Name = "Rat";
            HealthPoints = 10;
            ElementSymbol = 'r';
            Color = ConsoleColor.Red;
            Position = position;
            AttackDice = new Dice(1, 6, 3);
            DefenceDice = new Dice(1, 6, 1);
        }
        public override Position Updater(Player player)
        {
            int dx = 0, dy = 0;

            if (RNG.Instance.Next(0, 2) == 0)
            {
                dx = RNG.Instance.Next(-1, 2);
                dy = 0;
            }
            else
            {
                dx = 0;
                dy = RNG.Instance.Next(-1, 2);
            }
            return Position + new Position(dx, dy);
        }
    }
}
