namespace task11.Models.ViewModels
{
    public class DocFilterVM
    {
        public List<Doctor> Doctors { get; set; } = new List<Doctor>();
        public List<Specialization> Specializations { get; set; } = new List<Specialization>();

        public int? SpcId { get; set; }
        public string? SearchName { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }

}
