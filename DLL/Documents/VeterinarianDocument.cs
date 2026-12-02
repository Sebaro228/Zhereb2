using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DLL.Documents
{
    public class VeterinarianDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("isOnDuty")]
        public bool IsOnDuty { get; set; }

        [BsonElement("appointments")]
        public List<MedicalCardEntryDocument> Appointments { get; set; } = new();

        [BsonElement("startDutyTime")]
        public TimeOnly StartDutyTime { get; set; }

        [BsonElement("endDutyTime")]
        public TimeOnly EndDutyTime { get; set; }
    }
}
