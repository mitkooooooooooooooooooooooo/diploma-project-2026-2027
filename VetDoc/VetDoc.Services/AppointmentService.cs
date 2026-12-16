using Microsoft.EntityFrameworkCore;
using VetDoc.Data;
using VetDoc.Data.Models;

namespace VetDoc.Services
{
    public class AppointmentService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DateTime>> GetBusyTimesAsync(int clinicId, DateTime from, DateTime to)
        {
            return await _context.Appointments
                .Where(a => a.ClinicId == clinicId && a.Status != AppointmentStatus.Rejected && a.StartTime >= from && a.StartTime < to)
                .Select(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<string?> BookAsync(Appointment appointment, string userId)
        {
            var time = appointment.StartTime;

            if (time <= DateTime.Now)
            {
                return "Не може да запазите час в миналото.";
            }

            if (time.Hour < 9 || time.Hour >= 17 || time.Minute % 30 != 0 || time.Second != 0)
            {
                return "Невалиден час.";
            }

            if (appointment.Reason?.Length > 300)
            {
                return "Причината трябва да е до 300 символа.";
            }

            if (!await _context.Pets.AnyAsync(p => p.Id == appointment.PetId && p.OwnerId == userId))
            {
                return "Изберете свой любимец.";
            }

            if (!await _context.Clinics.AnyAsync(c => c.Id == appointment.ClinicId))
            {
                return "Невалидна клиника.";
            }

            if (!await _context.Services.AnyAsync(s => s.Id == appointment.ServiceId))
            {
                return "Невалидна услуга.";
            }

            var isTaken = await _context.Appointments.AnyAsync(a => a.ClinicId == appointment.ClinicId
                && a.StartTime == time
                && a.Status != AppointmentStatus.Rejected);

            if (isTaken)
            {
                return "Този час вече е зает.";
            }

            appointment.Status = AppointmentStatus.Pending;
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<List<Appointment>> GetForUserAsync(string userId)
        {
            return await _context.Appointments
                .Include(a => a.Clinic)
                .Include(a => a.Service)
                .Include(a => a.Pet)
                .Where(a => a.Pet.OwnerId == userId)
                .OrderByDescending(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                .Include(a => a.Clinic)
                .Include(a => a.Service)
                .Include(a => a.Pet)
                .ThenInclude(p => p.Owner)
                .OrderBy(a => a.Status)
                .ThenBy(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<bool> ChangeStatusAsync(int id, AppointmentStatus status)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null || appointment.Status != AppointmentStatus.Pending)
            {
                return false;
            }

            appointment.Status = status;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
