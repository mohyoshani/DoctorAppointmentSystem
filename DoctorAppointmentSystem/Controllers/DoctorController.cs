using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointmentSystem.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ApllicationDbContext _context;
        public DoctorController()
        {
            _context = new ApllicationDbContext();
        }
        public IActionResult Index()
        {
            var doctors = _context.Doctors.Skip(0).Take(7);
            return View(doctors.AsEnumerable());
        }
    }
}
