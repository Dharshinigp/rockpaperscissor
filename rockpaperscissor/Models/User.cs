using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RockPaperScissorsApp.Models
{
    public class User
    {
        // MongoDB ObjectId
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        // Username of the user
        [BsonElement("Username")]
        public string Username { get; set; }

        // Password of the user
        [BsonElement("Password")]
        public string Password { get; set; }
    }
}