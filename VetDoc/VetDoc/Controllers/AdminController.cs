using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetDoc.Data.Models;
using VetDoc.Services;

namespace VetDoc.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppointmentService _appointmentService;

        public AdminController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        public async Task<IActionResult> Index()
        {
            var appointments = await _appointmentService.GetAllAsync();

            return View(appointments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            await _appointmentService.ChangeStatusAsync(id, AppointmentStatus.Confirmed);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            await _appointmentService.ChangeStatusAsync(id, AppointmentStatus.Rejected);

            return RedirectToAction("Index");
        }
    }
}
