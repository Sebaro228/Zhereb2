using MongoDB.Bson;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Zhereb2.Models
{
    public class Veterinarian
    {
        [Key]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();
        [Required(ErrorMessage = "The field is necessarily")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The name is too short or too long.")]
        public string Name { get; set; } = "";
        public bool IsOnDuty { get; set; }
        [JsonIgnore]
        public List<MedicalCardEntry> Appointments { get; set; } = new List<MedicalCardEntry>();
        [Required(ErrorMessage = "The field is necessarily")]
        [DataType(DataType.Time)]
        public TimeOnly StartDutyTime { get; set; }
        [Required(ErrorMessage = "The field is necessarily")]
        [DataType(DataType.Time)]
        public TimeOnly EndDutyTime { get; set; }
    }
}
