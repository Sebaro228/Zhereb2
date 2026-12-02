using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Zhereb2.Models.Enums;

namespace DLL.Documents
{
    public class MedicalCardEntryDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("appointmentTime")]
        public DateTime AppointmentTime { get; set; }

        [BsonElement("revaccinationDate")]
        [BsonIgnoreIfNull]
        public DateOnly? RevaccinationDate { get; set; }

        [BsonElement("status")]
        [BsonRepresentation(BsonType.String)]
        public Status Status { get; set; } = Status.Scheduled;

        [BsonElement("petId")]
        public string PetId { get; set; } = string.Empty;

        [BsonElement("veterinarianId")]
        public string VeterinarianId { get; set; } = string.Empty;

        [BsonElement("totalPrice")]
        public double TotalPrice { get; set; }

        [BsonElement("diagnosis")]
        [BsonIgnoreIfNull]
        public string? Diagnosis { get; set; }

        [BsonElement("doctorRecommendations")]
        [BsonIgnoreIfNull]
        public string? DoctorRecommendations { get; set; }
    }
}
