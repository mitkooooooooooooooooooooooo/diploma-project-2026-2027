using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetDoc.Data;
using VetDoc.Data.Models;

namespace VetDoc.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AppointmentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Create(int? clinicId, int? petId)
        {
            var clinics = _context.Clinics.ToList();
            var selectedId = clinicId ?? clinics.First().Id;
            var userId = _userManager.GetUserId(User);
            var firstDay = DateTime.Today;
            var lastDay = firstDay.AddDays(5);

            ViewBag.Services = _context.Services.ToList();
            ViewBag.Clinics = clinics;
            ViewBag.ClinicId = selectedId;
            ViewBag.Pets = _context.Pets.Where(p => p.OwnerId == userId).ToList();
            ViewBag.PetId = petId;
            ViewBag.BusyTimes = _context.Appointments
                .Where(a => a.ClinicId == selectedId && !a.IsCancelled && a.StartTime >= firstDay && a.StartTime < lastDay)
                .Select(a => a.StartTime)
                .ToList();

            return View();
        }
    }
}
