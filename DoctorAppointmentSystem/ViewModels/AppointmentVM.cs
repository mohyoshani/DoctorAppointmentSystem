using NuGet.Packaging.Signing;

namespace DoctorAppointmentSystem.ViewModels
{
    public class AppointmentVM
    {
        //public Doctor Doctor { get; set; } = null!;
        public int DoctorId { get; set; }
        public DateOnly AppointementDate { get; set; }
        public TimeOnly SessionTime { get; set; }

        public string PatientName { get; set; }
    }
}
