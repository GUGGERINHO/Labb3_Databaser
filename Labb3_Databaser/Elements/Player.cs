using MongoDB.Bson.Serialization.Attributes;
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
        public PlayerClass Class {  get; set; }
        public int HealthPoints { get; internal set; }
        public string Name { get; private set; }
        public Dice AttackDice { get; private set; }
        public Dice DefenceDice { get; private set; }
        public Player(Position position, PlayerClass playerClass)
        {
            Class = playerClass;
            Name = playerClass.Name;
            HealthPoints = 100;
            ElementSymbol = playerClass.Symbol[0];
            Color = playerClass.Color;
            Position = position;
            AttackDice = new Dice(2, 6, 2);
            DefenceDice = new Dice(2, 6, 0);
        }
    }
}
