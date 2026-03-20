using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointmentSystem.Controllers
{

    public class AppointmentController : Controller
    {
        private readonly ApllicationDbContext _context;

        public AppointmentController()
        {
            _context = new();
        }

        public IActionResult Index()
        {
            var appointments = _context.Appointments.Include(a => a.Doctor) .ToList();
            return View(appointments);
        }

        [HttpGet]
        public IActionResult Create(int Id)
        {
            var doctor = _context.Doctors.Find(Id);
                
            return View(doctor);
        }
        [HttpPost]
        public IActionResult Create(Appointment appointment)
        {
            bool isBooked = _context.Appointments
       .Any(a =>
       a.DoctorId == appointment.DoctorId &&
       a.AppointmentDate == appointment.AppointmentDate &&
       a.SessionTime == appointment.SessionTime  );
            if (!isBooked)
            {
                appointment.Id = 0;
                _context.Appointments.Add(appointment);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return BadRequest("This appointment is already booked.");
            }
        }
    }
}
