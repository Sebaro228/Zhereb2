using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Zhereb2.Models.Enums;

namespace DLL.Documents
{
    public class PetDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("microchipNumber")]
        [BsonIgnoreIfNull]
        public string? MicrochipNumber { get; set; }

        [BsonElement("species")]
        [BsonRepresentation(BsonType.String)]
        public Species Species { get; set; }

        [BsonElement("vaccinStatus")]
        [BsonRepresentation(BsonType.String)]
        public VaccinStatus VaccinStatus { get; set; }

        [BsonElement("breed")]
        public string Breed { get; set; } = string.Empty;

        [BsonElement("isStray")]
        public bool IsStray { get; set; }

        [BsonElement("age")]
        public int Age { get; set; }

        [BsonElement("emergency")]
        public bool Emergency { get; set; }
    }
}
