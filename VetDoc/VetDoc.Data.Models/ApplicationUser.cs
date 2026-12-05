using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VetDoc.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; } = null!;

        [Required, StringLength(50)]
        public string LastName { get; set; } = null!;

        public List<Pet> Pets { get; set; } = new List<Pet>();
    }
}
