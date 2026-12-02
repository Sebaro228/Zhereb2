using Zhereb2.Models.Enums;

namespace BLL.DTOs
{
    public class CreatePetDto
    {
        public string Name { get; set; } = "";
        public string? MicrochipNumber { get; set; }
        public Species Species { get; set; }
        public VaccinStatus VaccinStatus { get; set; }
        public string Breed { get; set; } = "";
        public bool IsStray { get; set; }
        public int Age { get; set; }
        public bool Emergency { get; set; }
    }
}
