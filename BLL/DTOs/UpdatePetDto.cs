using Zhereb2.Models.Enums;

namespace BLL.DTOs
{
    public class UpdatePetDto
    {
        public string Name { get; set; } = "";
        public string? MicrochipNumber { get; set; }
        public VaccinStatus VaccinStatus { get; set; }
        public bool IsStray { get; set; }
        public int Age { get; set; }
        public bool Emergency { get; set; }
    }
}
