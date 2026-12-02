using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DLL.Documents
{
    public class RefreshTokenDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("token")]
        public string Token { get; set; } = string.Empty;

        [BsonElement("expired")]
        public DateTime Expired { get; set; }

        [BsonElement("created")]
        public DateTime Created { get; set; }

        [BsonElement("isRevoked")]
        public bool IsRevoked { get; set; }

        [BsonElement("userId")]
        public string UserId { get; set; } = string.Empty;
    }
}
