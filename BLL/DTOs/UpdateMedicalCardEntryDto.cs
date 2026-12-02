using Zhereb2.Models.Enums;

namespace BLL.DTOs
{
    public class UpdateMedicalCardEntryDto
    {
        public DateTime AppointmentTime { get; set; }
        public Status Status { get; set; }
        public double TotalPrice { get; set; }
        public string? Diagnosis { get; set; }
        public string? DoctorRecommendations { get; set; }
    }
}
