
using Labb3_Databaser;
using System;
using System.Xml.Serialization;

string choice = "";
while (choice != "1" || choice != "2" || choice != "3")
{
    Console.WriteLine("Select between the playable classes: 1.Warrior 2.Paladin 3.Archer");
    Console.WriteLine("Press enter after choice");
    choice = Console.ReadLine();
}
// Create Player classes and make IF statement that selects according class depending on choice value
LevelData level = new LevelData();
level.Load("Levels/Level1.txt");

Player player = new Player(level.PlayerStart, );

GameLoop gameloop = new GameLoop(level, player);
Console.CursorVisible = false;
gameloop.Run();