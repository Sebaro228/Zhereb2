using MongoDB.Bson;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Zhereb2.Models.Enums;

namespace Zhereb2.Models
{
    public class Pet
    {
        [Key]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();
        [Required(ErrorMessage = "The field is necessarily")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The name is too short or too long")]
        public string Name { get; set; } = "";
        [RegularExpression(@"^\d{15}$", ErrorMessage = "Microchip number must include exactly 15 digits")]
        public string? MicrochipNumber { get; set; }
        [Required(ErrorMessage = "The field is necessarily")]
        [EnumDataType(typeof(Species))]
        public Species Species { get; set; }
        [EnumDataType(typeof(VaccinStatus))]
        public VaccinStatus VaccinStatus { get; set; } 
        [Required(ErrorMessage = "The field is necessarily")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The breed is too short or too long")]
        public string Breed { get; set; } = "";
        public bool IsStray { get; set; } 
        [Range(0, 50, ErrorMessage = "Pet age must be in range [0; 50].")]     
        public int Age { get; set; }
        public bool Emergency { get; set; } 
    }
}