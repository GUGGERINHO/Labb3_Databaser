
using Labb3_Databaser;
using MongoDB.Driver;
using System;
using System.Xml.Serialization;

Database database = new Database();
var existingSave = database.GameState.Find(_ => true).SortByDescending(g => g.LastSaved).FirstOrDefault();

GameState currentGame = null;
Player player;
LevelData level;

if(existingSave != null)
{
    Console.WriteLine("A saved game was found. Do you want to continue it or start a new game?");
    Console.WriteLine("1. Continue saved game");
    Console.WriteLine("2. Start a new game");

    string choice;
    while (true)
    {
        choice = Console.ReadLine();
        if (choice == "1" || choice == "2")
        {
            break;
        }
        else
        {
            Console.WriteLine("Invalid choice. Please type 1 or 2.");
        }
    }
    Console.Clear();
    if (choice == "1")
    {
        currentGame = existingSave;
        player = currentGame.Player;

        level = new LevelData();
        level.Elements.AddRange(currentGame.Enemies);
        level.Elements.AddRange(currentGame.Walls);
    }
    else
    {
        database.GameState.DeleteMany(_ => true);
        level = new LevelData();
        level.Load("Levels/Level1.txt");

        var classes = database.PlayerClass.Find(_ => true).ToList();

        Console.WriteLine("Select between the playable classes: ");
        for (int i = 0; i < classes.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {classes[i].Name}");
        }
        int selectedIndex;
        Console.WriteLine("Please press enter after choice.");
        while (!int.TryParse(Console.ReadLine(), out selectedIndex) || selectedIndex < 1 || selectedIndex > classes.Count)
        {
            Console.WriteLine("Invalid choice, please try again.");
        }
        Console.Clear();
        player = new Player(level.PlayerStart, classes[selectedIndex - 1]);
    }
}
else
{
    level = new LevelData();
    level.Load("Levels/Level1.txt");

    var classes = database.PlayerClass.Find(_ => true).ToList();

    Console.WriteLine("Select between the playable classes: ");
    for (int i = 0; i < classes.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {classes[i].Name}");
    }
    int selectedIndex;
    Console.WriteLine("Please press enter after choice.");
    while (!int.TryParse(Console.ReadLine(), out selectedIndex) || selectedIndex < 1 || selectedIndex > classes.Count)
    {
        Console.WriteLine("Invalid choice, please try again.");
    }
    Console.Clear();
    player = new Player(level.PlayerStart, classes[selectedIndex - 1]);
}

GameLoop gameloop = new GameLoop(level, player, currentGame, database);
Console.CursorVisible = false;
gameloop.Run();