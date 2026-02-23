using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Databaser
{
    public class GameState
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public Player Player { get; set; }
        public List<Enemy> Enemies { get; set; }
        public List<Wall> Walls { get; set; }

        public void SaveGame(Database db)
        {
            db.GameState.ReplaceOne(g => g.Id == this.Id, this, new MongoDB.Driver.ReplaceOptions { IsUpsert = true });
        }
        public GameState LoadGame(Database db, ObjectId id)
        {
            return db.GameState.Find(g => g.Id == id).FirstOrDefault();
        }
    }
}
