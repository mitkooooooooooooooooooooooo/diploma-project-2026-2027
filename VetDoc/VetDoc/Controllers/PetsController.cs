using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetDoc.Data;
using VetDoc.Data.Models;

namespace VetDoc.Controllers
{
    [Authorize]
    public class PetsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PetsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var pets = await _context.Pets.Where(p => p.OwnerId == userId).ToListAsync();

            return View(pets);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pet pet)
        {
            pet.OwnerId = _userManager.GetUserId(User)!;
            ModelState.Remove("OwnerId");
            ModelState.Remove("Owner");

            if (!ModelState.IsValid)
            {
                return View(pet);
            }

            _context.Pets.Add(pet);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var pet = await FindUserPetAsync(id);

            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Pet input)
        {
            var pet = await FindUserPetAsync(id);

            if (pet == null)
            {
                return NotFound();
            }

            ModelState.Remove("OwnerId");
            ModelState.Remove("Owner");

            if (!ModelState.IsValid)
            {
                return View(input);
            }

            pet.Species = input.Species;
            pet.Name = input.Name;
            pet.Breed = input.Breed;
            pet.Gender = input.Gender;
            pet.Age = input.Age;
            pet.Weight = input.Weight;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var pet = await FindUserPetAsync(id);

            if (pet == null)
            {
                return NotFound();
            }

            var hasAppointments = await _context.Appointments.AnyAsync(a => a.PetId == id);

            if (hasAppointments)
            {
                TempData["Error"] = "Не може да изтриете любимец, който има запазени часове.";
                return RedirectToAction("Index");
            }

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        private async Task<Pet?> FindUserPetAsync(int id)
        {
            var userId = _userManager.GetUserId(User);

            return await _context.Pets.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);
        }
    }
}
