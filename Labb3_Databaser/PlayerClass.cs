using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Databaser
{
    public class PlayerClass
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public string Name { get; set; }
        public string Symbol { get; set; }
        public ConsoleColor Color { get; set; }
    }
}
