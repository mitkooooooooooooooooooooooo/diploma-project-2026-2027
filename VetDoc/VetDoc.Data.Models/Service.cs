using System.ComponentModel.DataAnnotations;

namespace VetDoc.Data.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = null!;

        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
