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
        }

        
        public IMongoCollection<GameState> GameState => _database.GetCollection<GameState>("GameStates");

        public IMongoCollection<PlayerClass> PlayerClass => _database.GetCollection<PlayerClass>("PlayerClasses");
    }
}
