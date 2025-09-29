using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using task11.DataAccess;
using task11.Models;
using task11.Models.ViewModels;

namespace task11.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _dbContext = new ApplicationDbContext();
        public IActionResult Index(int? spcId, string searchName, int page = 1, int pageSize = 2)
        {
            var doctors = _dbContext.Doctors
               .Include(d => d.Specialization)
               .AsQueryable();

            if (spcId.HasValue && spcId > 0)
            {
                doctors = doctors.Where(d => d.SpecializationId == spcId);
            }

            if (!string.IsNullOrEmpty(searchName))
            {
                doctors = doctors.Where(d => d.Name.Contains(searchName));
            }

            
            var totalCount = doctors.Count();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

           
            var pagedDoctors = doctors
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var viewModel = new DocFilterVM
            {
                Doctors = pagedDoctors,
                Specializations = _dbContext.Specializations.ToList(),
                SpcId = spcId,
                SearchName = searchName,
                CurrentPage = page,
                TotalPages = totalPages
            };

            return View(viewModel);
        }

        public IActionResult Enroll(int Id)
        {
            var doctor = _dbContext.Doctors.FirstOrDefault(d => d.Id == Id);

            if (doctor == null) return NotFound();

            var appointment = new Appointment
            {
                DoctorId = doctor.Id,
                Doctor = doctor
            };

            return View(appointment);
        }

        [HttpPost]
        public IActionResult Enroll(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                appointment.Doctor = _dbContext.Doctors.Find(appointment.DoctorId);
                return View(appointment);
            }

            _dbContext.Appointments.Add(appointment);
            _dbContext.SaveChanges();   

            return RedirectToAction(nameof(Reservations));
        }


       
        private List<TimeOnly> GetAvailableAppointmentsInternal(int doctorId, DateTime date)
        {
            if (date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday)
                return new List<TimeOnly>();

            var bookedTimes = _dbContext.Appointments
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date)
                .Select(a => a.AppointmentTime)
                .ToList();

            var AvailableAppointments = new List<TimeOnly>();
            var start = new TimeOnly(8, 0);
            var end = new TimeOnly(17, 0);

            var current = start;
            while (current <= end)
            {
                if (!bookedTimes.Contains(current))
                    AvailableAppointments.Add(current);

                current = current.AddMinutes(30);
            }

            return AvailableAppointments;
        }

      
        [HttpGet]
        public IActionResult GetAvailableAppointments(int doctorId, DateTime date)
        {
            var available = GetAvailableAppointmentsInternal(doctorId, date)
                .Select(t => t.ToString("HH:mm"))
                .ToList();

            return Json(available);
        }


        public IActionResult SelectDate(int doctorId, DateTime date)
        {
            var doctor = _dbContext.Doctors.FirstOrDefault(d => d.Id == doctorId);

            if (doctor == null) return NotFound();

            var availableSlots = GetAvailableAppointmentsInternal(doctorId, date);

            var viewModel = new AppointmentVM
            {
                Doctor = doctor,
                Date = date,
                DoctorId = doctorId,
                AvailableAppointment = availableSlots
            };

            return View(viewModel);
        }

        public IActionResult Reservations()
        {
            var count = _dbContext.Appointments.Count();
            ViewBag.Count = count;
            var reservations = _dbContext.Appointments
                .Include(a => a.Doctor) 
                .ToList();

            return View(reservations);
        }





    }


}

