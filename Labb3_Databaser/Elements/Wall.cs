using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Databaser
{
    public class Wall : LevelElement
    {
        public Wall(Position position)
        {
            Color = ConsoleColor.White;
            ElementSymbol = '#';
            Position = position;
        }
    }
}
