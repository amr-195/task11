namespace task11.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public string PName{ get; set; }
        = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public TimeOnly AppointmentTime { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }
    }
}
