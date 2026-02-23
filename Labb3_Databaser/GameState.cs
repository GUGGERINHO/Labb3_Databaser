using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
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
    }
}
