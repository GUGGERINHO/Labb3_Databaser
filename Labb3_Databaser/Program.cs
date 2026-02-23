
using Labb3_Databaser;
using MongoDB.Driver;
using System;
using System.Xml.Serialization;

Database database = new Database();
var classes = database.PlayerClass.Find(_ => true).ToList();


Console.WriteLine("Select between the playable classes: ");
for (int i = 0; i < classes.Count; i++)
{
    Console.WriteLine($"{i + 1}. {classes[i].Name}");
}
int selectedIndex;
Console.WriteLine("Please press enter after choice.");
while (true)
{
    string input = Console.ReadLine();
    if(int.TryParse(input, out selectedIndex) && selectedIndex >= 1 && selectedIndex <= classes.Count)
    {
        break;
    }
    Console.WriteLine("Invalid choice, please try again.");
}
Console.Clear();

PlayerClass selectedClass = classes[selectedIndex - 1];

LevelData level = new LevelData();
level.Load("Levels/Level1.txt");

Player player = new Player(level.PlayerStart, selectedClass);

GameLoop gameloop = new GameLoop(level, player);
Console.CursorVisible = false;
gameloop.Run();