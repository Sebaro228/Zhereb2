namespace BLL.DTOs
{
    public class CreateMedicalCardEntryDto
    {
        public DateTime AppointmentTime { get; set; }
        public string PetId { get; set; } = "";
        public string VeterinarianId { get; set; } = "";
        public bool IsVaccination { get; set; }
    }
}
