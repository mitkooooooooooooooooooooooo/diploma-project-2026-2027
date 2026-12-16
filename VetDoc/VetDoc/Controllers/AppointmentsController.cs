using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetDoc.Data;
using VetDoc.Data.Models;
using VetDoc.Services;

namespace VetDoc.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppointmentService _appointmentService;

        public AppointmentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, AppointmentService appointmentService)
        {
            _context = context;
            _userManager = userManager;
            _appointmentService = appointmentService;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var appointments = await _appointmentService.GetForUserAsync(userId);

            return View(appointments);
        }

        public async Task<IActionResult> Create(int? clinicId)
        {
            var clinics = await _context.Clinics.ToListAsync();
            var selectedId = clinicId ?? clinics.First().Id;
            var userId = _userManager.GetUserId(User);
            var firstDay = DateTime.Today;

            ViewBag.Services = await _context.Services.ToListAsync();
            ViewBag.Clinics = clinics;
            ViewBag.ClinicId = selectedId;
            ViewBag.Pets = await _context.Pets.Where(p => p.OwnerId == userId).ToListAsync();
            ViewBag.BusyTimes = await _appointmentService.GetBusyTimesAsync(selectedId, firstDay, firstDay.AddDays(5));

            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int clinicId, int petId, int serviceId, string? reason, DateTime startTime)
        {
            var appointment = new Appointment
            {
                ClinicId = clinicId,
                PetId = petId,
                ServiceId = serviceId,
                Reason = reason,
                StartTime = startTime
            };

            var userId = _userManager.GetUserId(User)!;
            var error = await _appointmentService.BookAsync(appointment, userId);

            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction("Create", new { clinicId });
            }

            TempData["Success"] = "Часът е запазен и чака потвърждение от клиниката.";
            return RedirectToAction("Index");
        }
    }
}
