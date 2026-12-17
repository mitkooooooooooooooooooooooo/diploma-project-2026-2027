using Microsoft.EntityFrameworkCore;
using VetDoc.Data;
using VetDoc.Data.Models;
using VetDoc.Services;

namespace VetDoc.Tests
{
    public class AppointmentServiceTests
    {
        private ApplicationDbContext _context = null!;
        private AppointmentService _service = null!;
        private DateTime _tomorrowAtTen;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);

            _context.Users.Add(new ApplicationUser { Id = "user1", UserName = "user1", FirstName = "Иван", LastName = "Петров" });
            _context.Users.Add(new ApplicationUser { Id = "user2", UserName = "user2", FirstName = "Мария", LastName = "Иванова" });
            _context.Clinics.Add(new Clinic { Id = 1, Name = "Клиника", City = "София", Address = "ул. Витоша 1" });
            _context.Services.Add(new Service { Id = 1, Name = "Ваксинация" });
            _context.Pets.Add(new Pet { Id = 1, Name = "Рекс", Species = "Куче", Gender = "Мъжки", Age = 3, Weight = 12, OwnerId = "user1" });
            _context.SaveChanges();

            _service = new AppointmentService(_context);
            _tomorrowAtTen = DateTime.Today.AddDays(1).AddHours(10);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private Appointment NewAppointment(DateTime startTime)
        {
            return new Appointment { ClinicId = 1, PetId = 1, ServiceId = 1, StartTime = startTime };
        }

        [Test]
        public async Task BookAsync_FreeSlot_SavesAppointmentAsPending()
        {
            var error = await _service.BookAsync(NewAppointment(_tomorrowAtTen), "user1");

            var saved = await _context.Appointments.SingleAsync();
            Assert.That(error, Is.Null);
            Assert.That(saved.Status, Is.EqualTo(AppointmentStatus.Pending));
        }

        [Test]
        public async Task BookAsync_TakenSlot_ReturnsError()
        {
            await _service.BookAsync(NewAppointment(_tomorrowAtTen), "user1");

            var error = await _service.BookAsync(NewAppointment(_tomorrowAtTen), "user1");

            Assert.That(error, Is.EqualTo("Този час вече е зает."));
            Assert.That(await _context.Appointments.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task BookAsync_PastTime_ReturnsError()
        {
            var error = await _service.BookAsync(NewAppointment(DateTime.Today.AddDays(-1).AddHours(10)), "user1");

            Assert.That(error, Is.EqualTo("Не може да запазите час в миналото."));
        }

        [Test]
        public async Task BookAsync_OutsideWorkingHours_ReturnsError()
        {
            var error = await _service.BookAsync(NewAppointment(DateTime.Today.AddDays(1).AddHours(20)), "user1");

            Assert.That(error, Is.EqualTo("Невалиден час."));
        }

        [Test]
        public async Task BookAsync_PetOfAnotherUser_ReturnsError()
        {
            var error = await _service.BookAsync(NewAppointment(_tomorrowAtTen), "user2");

            Assert.That(error, Is.EqualTo("Изберете свой любимец."));
        }

        [Test]
        public async Task ChangeStatusAsync_Rejected_MakesSlotFreeAgain()
        {
            var first = NewAppointment(_tomorrowAtTen);
            await _service.BookAsync(first, "user1");

            await _service.ChangeStatusAsync(first.Id, AppointmentStatus.Rejected);
            var error = await _service.BookAsync(NewAppointment(_tomorrowAtTen), "user1");

            Assert.That(error, Is.Null);
        }

        [Test]
        public async Task ChangeStatusAsync_NotPending_ReturnsFalse()
        {
            var appointment = NewAppointment(_tomorrowAtTen);
            await _service.BookAsync(appointment, "user1");
            await _service.ChangeStatusAsync(appointment.Id, AppointmentStatus.Confirmed);

            var changed = await _service.ChangeStatusAsync(appointment.Id, AppointmentStatus.Rejected);

            Assert.That(changed, Is.False);
        }
    }
}
