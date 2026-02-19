using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Databaser
{
    public abstract class Enemy : LevelElement
    {
        public string Name { get; protected set; }
        public int HealthPoints { get; internal set; }
        public Dice AttackDice { get; protected set; }
        public Dice DefenceDice { get; protected set; }
        public abstract Position Updater(Player player);
    }
}
