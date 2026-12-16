using System.ComponentModel.DataAnnotations;

namespace VetDoc.Data.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public DateTime StartTime { get; set; }

        [StringLength(300)]
        public string? Reason { get; set; }

        public AppointmentStatus Status { get; set; }

        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = null!;

        public int PetId { get; set; }
        public Pet Pet { get; set; } = null!;

        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;
    }
}
