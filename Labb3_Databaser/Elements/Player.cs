using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Databaser
{
    public class Player : LevelElement
    {
        public int HealthPoints { get; internal set; }
        public string Name { get; private set; }

        public Dice AttackDice { get; private set; }
        public Dice DefenceDice { get; private set; }
        public Player(Position position)
        {
            Name = "Player";
            HealthPoints = 100;
            ElementSymbol = '@';
            Color = ConsoleColor.Cyan;
            Position = position;
            AttackDice = new Dice(2, 6, 2);
            DefenceDice = new Dice(2, 6, 0);
        }
    }
}
