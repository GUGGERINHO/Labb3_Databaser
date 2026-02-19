
using Labb3_Databaser;
using System;

LevelData level = new LevelData();
level.Load("Levels/Level1.txt");

Player player = new Player(level.PlayerStart);

GameLoop gameloop = new GameLoop(level, player);
Console.CursorVisible = false;
gameloop.Run();