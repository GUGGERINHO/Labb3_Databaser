using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Databaser
{
    public class Database
    {
        private readonly IMongoDatabase _database;

        public Database()
        {
            var client = new MongoClient("mongodb://localhost:27017");

            _database = client.GetDatabase("GustavPalmqvistDennisDenizi");

            SeedPlayerClasses();
        }
        public IMongoCollection<GameState> GameState => _database.GetCollection<GameState>("GameStates");

        public IMongoCollection<PlayerClass> PlayerClass => _database.GetCollection<PlayerClass>("PlayerClasses");

        private void SeedPlayerClasses()
        {
            var existingClasses = PlayerClass.Find(_ => true).ToList();

            if(existingClasses.Count == 0)
            {
                var classes = new List<PlayerClass>
                {
                    new PlayerClass { Name = "Warrior", Symbol = "W", Color = ConsoleColor.DarkRed},
                    new PlayerClass { Name = "Paladin", Symbol = "P", Color = ConsoleColor.Magenta},
                    new PlayerClass { Name = "Archer", Symbol = "A", Color = ConsoleColor.DarkGreen}
                };

                PlayerClass.InsertMany(classes);
            }
        }
    }
}
