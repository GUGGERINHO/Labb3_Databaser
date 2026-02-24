using Labb3_Databaser.Elements;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Databaser
{
    public class GameLoop
    {
        private bool _initializedFromSave = false;
        private GameState _gameState;
        private Database _database;

        private Player _player;
        private LevelData _levelData;
        private int TextCursorPosition = 0;
        private int TimesEnemyAttacked = 0;
        private bool CounterAttack = false;
        public GameLoop(LevelData levelData, Player player, GameState gameState, Database database)
        {
            this._gameState = gameState;
            this._levelData = levelData;
            this._player = player;
            this._database = database;
        }
        public void Run()
        {
            if(_gameState != null && !_initializedFromSave)
            {
                _player.Position = _gameState.Player.Position;
                _player.HealthPoints = _gameState.Player.HealthPoints;

                foreach(var enemy in _levelData.Elements.OfType<Enemy>())
                {
                    var savedEnemy = _gameState.Enemies.FirstOrDefault(e => e.Id == enemy.Id);
                    if (savedEnemy != null)
                    {
                        enemy.Position = savedEnemy.Position;
                        enemy.HealthPoints = savedEnemy.HealthPoints;
                    }
                }
                foreach(var wall in _levelData.Elements.OfType<Wall>())
                {
                    var savedWall = _gameState.Walls.FirstOrDefault(w => w.Id == wall.Id);
                    if (savedWall != null)
                    {
                        wall.HasBeenSeen = savedWall.HasBeenSeen;
                    }
                }
                _initializedFromSave = true;
            }
            bool running = true;

            while (running)
            {
                Position newPlayerPos = _player.Position;
                ConsoleKeyInfo keyPress;
                bool validInput = false;
                bool skipTurn = false;
                TextCursorPosition = 0;
                TimesEnemyAttacked = 0;

                UpdateVisibility();

                foreach (var element in _levelData.Elements)
                {
                    if (element.IsVisible)
                    {
                        element.Draw();
                    }
                    else if (element is Wall && element.HasBeenSeen)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.SetCursorPosition(element.Position.X, element.Position.Y);
                        Console.Write("#");
                        Console.ResetColor();
                    }
                    if (_player.IsVisible)
                    {
                        _player.Draw();
                    }
                }
                Console.SetCursorPosition(0, 18);
                Console.WriteLine($"Health: {_player.HealthPoints}");
                Console.SetCursorPosition(0, 23);
                Console.WriteLine($"Press Escape to save and exit the game                Use Arrow keys to move around and Space button to stand still");

                while (!validInput)
                {
                    keyPress = Console.ReadKey(true);
                    if (keyPress.Key == ConsoleKey.UpArrow || keyPress.Key == ConsoleKey.DownArrow || keyPress.Key == ConsoleKey.LeftArrow ||
                        keyPress.Key == ConsoleKey.RightArrow || keyPress.Key == ConsoleKey.Spacebar || keyPress.Key == ConsoleKey.Escape)
                    {
                        validInput = true;

                        switch (keyPress.Key)
                        {
                            case ConsoleKey.UpArrow:
                                newPlayerPos = new Position(newPlayerPos.X, newPlayerPos.Y - 1);
                                break;
                            case ConsoleKey.DownArrow:
                                newPlayerPos = new Position(newPlayerPos.X, newPlayerPos.Y + 1);
                                break;
                            case ConsoleKey.LeftArrow:
                                newPlayerPos = new Position(newPlayerPos.X - 1, newPlayerPos.Y);
                                break;
                            case ConsoleKey.RightArrow:
                                newPlayerPos = new Position(newPlayerPos.X + 1, newPlayerPos.Y);
                                break;
                            case ConsoleKey.Spacebar:
                                break;
                            case ConsoleKey.Escape:
                                Console.SetCursorPosition(0, 20);
                                Console.WriteLine("Do you want to save and quit the game?");
                                Console.WriteLine("Yes (Y) No (N)");
                                while (true)
                                {
                                    ConsoleKeyInfo escapePress = Console.ReadKey(true);
                                    if (escapePress.Key == ConsoleKey.Y)
                                    {
                                        var existingSave = _database.GameState.Find(_ => true).FirstOrDefault();
                                        if (existingSave != null)
                                        {
                                            _database.GameState.DeleteOne(g => g.Id == existingSave.Id);
                                        }
                                        var gameState = new GameState
                                        {
                                            Id = _gameState?.Id ?? ObjectId.GenerateNewId(),
                                            Player = _player,
                                            Enemies = _levelData.Elements.OfType<Enemy>().ToList(),
                                            Walls = _levelData.Elements.OfType<Wall>().ToList()
                                        };
                                        gameState.SaveGame(_database);

                                        running = false;
                                        return;
                                    }
                                    else if (escapePress.Key == ConsoleKey.N)
                                    {
                                        Console.SetCursorPosition(0, 20);
                                        Console.Write(new string(' ', Console.WindowWidth));
                                        Console.SetCursorPosition(0, 21);
                                        Console.Write(new string(' ', Console.WindowWidth));
                                        skipTurn = true;
                                        break;
                                    }
                                }
                                break;
                        }
                    }
                }
                if (skipTurn)
                {
                    continue;
                }

                Console.Clear();

                if (!IsWallBlocked(newPlayerPos) && !EnemyCollision(newPlayerPos))
                {
                    _player.Position = newPlayerPos;

                    var teleport = _levelData.Elements.OfType<Teleport>().FirstOrDefault(t => t.Position == _player.Position);
                    if (teleport != null)
                    {
                        LoadLevel(teleport.TargetLevelPath);
                        continue;
                    }
                }
                else if (!IsWallBlocked(newPlayerPos))
                {
                    Enemy enemyAtNewPos = GetEnemyAt(newPlayerPos);
                    if (enemyAtNewPos != null)
                    {
                        Combat(_player, enemyAtNewPos, playerInitiates: true);
                    }
                }
                foreach (var enemy in _levelData.Elements.OfType<Enemy>().ToList())
                {
                    Position desiredPosition = enemy.Updater(_player);

                    if (!IsWallBlocked(desiredPosition) && IsPlayerAt(desiredPosition))
                    {
                        Combat(_player, enemy, playerInitiates: false);
                        TimesEnemyAttacked++;
                    }
                    else if (!IsWallBlocked(desiredPosition) && !EnemyCollision(desiredPosition) && !IsPlayerAt(desiredPosition))
                    {
                        enemy.Position = desiredPosition;
                    }
                }
            }
        }
        private bool IsWallBlocked(Position pos)
        {
            return _levelData.Elements.Any(e => e.Position == pos && e is Wall);
        }
        private bool EnemyCollision(Position pos)
        {
            return _levelData.Elements.Any(e => e.Position == pos && e is Enemy);
        }
        private bool IsPlayerAt(Position pos)
        {

            return _player.Position == pos;
        }
        private Enemy GetEnemyAt(Position pos)
        {
            return _levelData.Elements.OfType<Enemy>().FirstOrDefault(e => e.Position == pos);
        }
        public void WriteColoredName(LevelElement character)
        {
            if (character is Player player)
            {
                Console.ForegroundColor = player.Color;
                Console.Write(player.Name);
            }
            else if (character is Enemy enemy)
            {
                Console.ForegroundColor = enemy.Color;
                Console.Write(enemy.Name);
            }
            Console.ResetColor();
        }
        private void UpdateVisibility()
        {
            const int viewRadius = 5;

            foreach (var element in _levelData.Elements)
            {
                int dx = element.Position.X - _player.Position.X;
                int dy = element.Position.Y - _player.Position.Y;
                double distance = Math.Sqrt(dx * dx + dy * dy);

                if (distance <= viewRadius)
                {
                    element.IsVisible = true;
                    element.HasBeenSeen = true;
                }
                else
                {
                    element.IsVisible = false;
                }
            }
            _player.IsVisible = true;
            _player.HasBeenSeen = true;
        }
        private void LoadLevel(string path)
        {
            _levelData = new LevelData();
            _levelData.Load(path);
            _player.Position = _levelData.PlayerStart;
            Console.Clear();
        }
        public void EnemyAttacksPlayer(Enemy enemy)
        {
            int attackRoll = enemy.AttackDice.Throw();
            int defenceRoll = _player.DefenceDice.Throw();
            int damage = attackRoll - defenceRoll;

            Console.SetCursorPosition(55, TextCursorPosition++);
            WriteColoredName(enemy);
            if (CounterAttack)
            {
                Console.Write($" ({enemy.HealthPoints} health) counterattacks ");
                WriteColoredName(_player);
                Console.Write($" ({_player.HealthPoints} health)");
            }
            else
            {
                Console.Write($" ({enemy.HealthPoints} health) attacks ");
                WriteColoredName(_player);
                Console.Write($" ({_player.HealthPoints} health)");
            }
            Console.SetCursorPosition(55, TextCursorPosition++);
            WriteColoredName(enemy);
            Console.Write($" rolls attack dice ({enemy.AttackDice}): {attackRoll}");

            Console.SetCursorPosition(55, TextCursorPosition++);
            WriteColoredName(_player);
            Console.Write($" rolls defence dice ({_player.DefenceDice}): {defenceRoll}");

            if (damage > 0)
            {
                _player.HealthPoints -= damage;

                Console.SetCursorPosition(55, TextCursorPosition++);
                WriteColoredName(_player);
                Console.Write($" takes {damage} damage. New health: {_player.HealthPoints}");
                TextCursorPosition++;
            }
            else
            {
                Console.SetCursorPosition(55, TextCursorPosition++);
                WriteColoredName(_player);
                Console.Write(" blocks the attack");
                TextCursorPosition++;
            }
        }
        private void Combat(Player player, Enemy enemy, bool playerInitiates)
        {
            if (playerInitiates)
            {
                int attackRoll = player.AttackDice.Throw();
                int defenceRoll = enemy.DefenceDice.Throw();
                int damage = attackRoll - defenceRoll;

                Console.SetCursorPosition(55, TextCursorPosition++);
                WriteColoredName(player);
                Console.Write($" ({player.HealthPoints} health) attacks ");
                WriteColoredName(enemy);
                Console.Write($" ({enemy.HealthPoints} health)");

                Console.SetCursorPosition(55, TextCursorPosition++);
                WriteColoredName(player);
                Console.Write($" rolls attack dice ({player.AttackDice}): {attackRoll}");

                Console.SetCursorPosition(55, TextCursorPosition++);
                WriteColoredName(enemy);
                Console.Write($" rolls defence dice ({enemy.DefenceDice}): {defenceRoll}");

                if (damage > 0)
                {
                    enemy.HealthPoints -= damage;

                    Console.SetCursorPosition(55, TextCursorPosition++);
                    WriteColoredName(enemy);
                    Console.Write($" takes {damage} damage. ");
                    if (enemy.HealthPoints > 0)
                    {
                        Console.Write($"Remaining health: {enemy.HealthPoints}");
                        TextCursorPosition++;
                    }
                    else
                    {
                        WriteColoredName(enemy);
                        Console.Write(" was slain");
                        _levelData.Elements.Remove(enemy);
                        TextCursorPosition++;
                    }
                }
                else
                {
                    Console.SetCursorPosition(55, TextCursorPosition++);
                    WriteColoredName(enemy);
                    Console.Write(" blocks the attack");
                    TextCursorPosition++;
                }
                if (enemy.HealthPoints > 0)
                {
                    CounterAttack = true;
                    EnemyAttacksPlayer(enemy);
                    CounterAttack = false;

                    if (player.HealthPoints < 0)
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.SetCursorPosition(16, 3);
                        Console.WriteLine(" -------------------");
                        Console.SetCursorPosition(16, 4);
                        Console.WriteLine("|                   |");
                        Console.SetCursorPosition(16, 5);
                        Console.WriteLine("|     GAME OVER     |");
                        Console.SetCursorPosition(16, 6);
                        Console.WriteLine("|                   |");
                        Console.SetCursorPosition(16, 7);
                        Console.WriteLine(" -------------------");
                        Console.ResetColor();
                        _database.GameState.DeleteMany(_ => true);
                        Environment.Exit(0);
                    }
                }
            }
            else
            {
                EnemyAttacksPlayer(enemy);

                if (player.HealthPoints > 0)
                {
                    int attackRoll = player.AttackDice.Throw();
                    int defenceRoll = enemy.DefenceDice.Throw();
                    int damage = attackRoll - defenceRoll;

                    Console.SetCursorPosition(55, TextCursorPosition++);
                    WriteColoredName(player);
                    Console.Write($" ({player.HealthPoints} health) counterattacks ");
                    WriteColoredName(enemy);
                    Console.Write($" ({enemy.HealthPoints} health)");

                    Console.SetCursorPosition(55, TextCursorPosition++);
                    WriteColoredName(player);
                    Console.Write($" rolls attack dice ({player.AttackDice}): {attackRoll}");

                    Console.SetCursorPosition(55, TextCursorPosition++);
                    WriteColoredName(enemy);
                    Console.Write($" rolls defence dice ({enemy.DefenceDice}): {defenceRoll}");
                    if (damage > 0)
                    {
                        enemy.HealthPoints -= damage;

                        Console.SetCursorPosition(55, TextCursorPosition++);
                        WriteColoredName(enemy);
                        Console.Write($" takes {damage} damage. ");
                        if (enemy.HealthPoints > 0)
                        {
                            Console.Write($"Remaining health: {enemy.HealthPoints}");
                        }
                    }
                    else
                    {
                        Console.SetCursorPosition(55, TextCursorPosition++);
                        WriteColoredName(enemy);
                        Console.Write(" blocks the counterattack");
                    }
                    if (enemy.HealthPoints <= 0)
                    {
                        WriteColoredName(enemy);
                        Console.Write(" was slain");
                        _levelData.Elements.Remove(enemy);
                    }
                }
                else
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.SetCursorPosition(16, 3);
                    Console.WriteLine(" -------------------");
                    Console.SetCursorPosition(16, 4);
                    Console.WriteLine("|                   |");
                    Console.SetCursorPosition(16, 5);
                    Console.WriteLine("|     GAME OVER     |");
                    Console.SetCursorPosition(16, 6);
                    Console.WriteLine("|                   |");
                    Console.SetCursorPosition(16, 7);
                    Console.WriteLine(" -------------------");
                    Console.ResetColor();
                    _database.GameState.DeleteMany(_ => true);
                    Environment.Exit(0);
                }
                TextCursorPosition += 5;
            }
        }
    }
}