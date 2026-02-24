using Labb3_Databaser.Elements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Labb3_Databaser
{
    public class LevelData
    {
        private List<LevelElement> _elements;
        public List<LevelElement> Elements => _elements;
        public Position PlayerStart { get; private set; }
        public LevelData()
        {
            _elements = new List<LevelElement>();
        }
        public void Load(string filename)
        {
            _elements.Clear();

            int y = 0;

            foreach (string line in File.ReadAllLines(filename))
            {
                for (int x = 0; x < line.Length; x++)
                {
                    char symbol = line[x];
                    Position position = new Position(x, y);

                    switch (symbol)
                    {
                        case '#':
                            _elements.Add(new Wall(position));
                            break;
                        case 'r':
                            _elements.Add(new Rat(position));
                            break;
                        case 's':
                            _elements.Add(new Snake(position));
                            break;
                        case '@':
                            PlayerStart = position;
                            break;
                        case 'T':
                            _elements.Add(new Teleport(position, "Levels/Level2.txt"));
                            break;
                        default:
                            break;
                    }
                }
                y++;
            }
        }
    }
}