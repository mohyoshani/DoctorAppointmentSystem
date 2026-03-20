namespace DoctorAppointmentSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [DaysHelper]
        public DateOnly AppointmentDate { get; set; }
        public string PatientName { get; set; } = null!;
        public int DoctorId { get; set; }
      
        [SessionTimeHelper]
        public TimeOnly SessionTime { get; set; }

        //Navigation property
        public Doctor Doctor { get; set; }

    }
}
