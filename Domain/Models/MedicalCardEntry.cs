using MongoDB.Bson;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Zhereb2.Models.Enums;

namespace Zhereb2.Models
{
    public class MedicalCardEntry
    {
        [Key]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();
        [Required(ErrorMessage = "The field is necessarily")]
        [DataType(DataType.Time)]
        public DateTime AppointmentTime { get; set; }
        [DataType(DataType.Time)]
        [JsonIgnore]
        public DateOnly? RevaccinationDate { get; set; }
        [Required]
        [EnumDataType(typeof(Status))]
        public Status Status { get; set; } = Status.Scheduled;
        [Required(ErrorMessage = "The field is necessarily")]
        public string PetId { get; set; } = "";
        [Required(ErrorMessage = "The field is necessarily")]
        public string VeterinarianId { get; set; } = "";
        [Range(0, 10000000000000000000, ErrorMessage = "Price cannot be negative")]
        [Column(TypeName = "decimal")]
        public double TotalPrice { get; set; }
        [StringLength(100, ErrorMessage = "The diagnosis is too long.")]
        public string? Diagnosis { get; set; }
        [StringLength(500, ErrorMessage = "The recomendations are too long.")]
        public string? DoctorRecommendations { get; set; }
    }
}
