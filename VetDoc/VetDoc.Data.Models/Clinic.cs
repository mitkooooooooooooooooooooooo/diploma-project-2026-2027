using System.ComponentModel.DataAnnotations;

namespace VetDoc.Data.Models
{
    public class Clinic
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [Required, StringLength(50)]
        public string City { get; set; } = null!;

        [Required, StringLength(200)]
        public string Address { get; set; } = null!;

        [StringLength(20)]
        public string? Phone { get; set; }

        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
