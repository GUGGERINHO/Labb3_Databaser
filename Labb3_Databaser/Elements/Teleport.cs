using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Databaser.Elements
{
    public class Teleport : LevelElement
    {
        [BsonId]
        public ObjectId Id { get; set; } = ObjectId.GenerateNewId();
        public string TargetLevelPath { get; set; }
        public Teleport(Position position, string targetLevelPath)
        {
            TargetLevelPath = targetLevelPath;
            Color = ConsoleColor.Cyan;
            ElementSymbol = 'T';
            Position = position;
        }
        public Teleport() { }
    }
}
