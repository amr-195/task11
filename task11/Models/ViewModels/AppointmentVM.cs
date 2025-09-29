namespace task11.Models.ViewModels
{
    public class AppointmentVM
    {
        public Doctor Doctor { get; set; }
        public DateTime Date { get; set; }
        public List<TimeOnly> AvailableAppointment { get; set; } = new List<TimeOnly>();
        public int DoctorId { get; set; }
        public TimeOnly SelectedTime { get; set; }
        public string PName { get; set; } = string.Empty;

    }
}
