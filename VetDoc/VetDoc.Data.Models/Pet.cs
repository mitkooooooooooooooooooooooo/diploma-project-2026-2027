using System.ComponentModel.DataAnnotations;

namespace VetDoc.Data.Models
{
    public class Pet
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = null!;

        [Required, StringLength(30)]
        public string Species { get; set; } = null!;

        [StringLength(50)]
        public string? Breed { get; set; }

        [Range(0, 50)]
        public int Age { get; set; }

        [Range(0.1, 200)]
        public double Weight { get; set; }

        [Required, StringLength(10)]
        public string Gender { get; set; } = null!;

        [Required]
        public string OwnerId { get; set; } = null!;
        public ApplicationUser Owner { get; set; } = null!;

        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
