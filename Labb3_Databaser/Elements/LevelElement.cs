using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Databaser
{
    public abstract class LevelElement
    {
        public Position Position { get; set; }
        public int X => Position.X;
        public int Y => Position.Y;
        public char ElementSymbol { get; protected set; }
        public ConsoleColor Color { get; protected set; }
        public bool IsVisible { get; set; }
        public bool HasBeenSeen { get; set; }
        public void Draw()
        {
            Console.SetCursorPosition(X, Y);
            Console.ForegroundColor = Color;
            Console.Write(ElementSymbol);
            Console.ResetColor();
        }
    }
}
