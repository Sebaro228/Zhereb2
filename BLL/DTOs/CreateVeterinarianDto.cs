namespace BLL.DTOs
{
    public class CreateVeterinarianDto
    {
        public string Name { get; set; } = "";
        public bool IsOnDuty { get; set; }
        public TimeOnly StartDutyTime { get; set; }
        public TimeOnly EndDutyTime { get; set; }
    }
}
