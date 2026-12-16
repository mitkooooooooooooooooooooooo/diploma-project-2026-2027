using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetDoc.Data.Models;

namespace VetDoc.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Service> Services { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Appointment>()
                .HasIndex(a => new { a.ClinicId, a.StartTime })
                .IsUnique()
                .HasFilter("[Status] <> 2");

            builder.Entity<Appointment>()
                .HasOne(a => a.Clinic)
                .WithMany(c => c.Appointments)
                .HasForeignKey(a => a.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Appointment>()
                .HasOne(a => a.Pet)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Restrict);

            SeedRoles(builder);
            SeedAdmin(builder);
            SeedClinics(builder);
            SeedServices(builder);
        }

        private static void SeedRoles(ModelBuilder builder)
        {
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "1", Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "1" },
                new IdentityRole { Id = "2", Name = "Client", NormalizedName = "CLIENT", ConcurrencyStamp = "2" }
            );
        }

        private static void SeedAdmin(ModelBuilder builder)
        {
            builder.Entity<ApplicationUser>().HasData(
                new ApplicationUser
                {
                    Id = "admin-1",
                    UserName = "doctor@vetdoc.bg",
                    NormalizedUserName = "DOCTOR@VETDOC.BG",
                    Email = "doctor@vetdoc.bg",
                    NormalizedEmail = "DOCTOR@VETDOC.BG",
                    EmailConfirmed = true,
                    FirstName = "Петър",
                    LastName = "Петров",
                    PasswordHash = "AQAAAAIAAYagAAAAEDFoQPHRuaIetjN9Bz2Mav1vwWrL63ddMfaqx/11NoZ8qzkKmqMPE3ngRr0YR3PC1g==",
                    SecurityStamp = "admin-1-security",
                    ConcurrencyStamp = "admin-1-concurrency"
                }
            );

            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string> { UserId = "admin-1", RoleId = "1" }
            );
        }

        private static void SeedClinics(ModelBuilder builder)
        {
            builder.Entity<Clinic>().HasData(
                new Clinic { Id = 1, Name = "Многопрофилна клиника", City = "София", Address = "ул. Витоша 15", Phone = "02 000 0001" },
                new Clinic { Id = 2, Name = "Дерматологична клиника", City = "София", Address = "бул. България 22", Phone = "02 000 0002" },
                new Clinic { Id = 3, Name = "Ортопедична клиника", City = "София", Address = "ул. Граф Игнатиев 8", Phone = "02 000 0003" },
                new Clinic { Id = 4, Name = "Очна клиника", City = "София", Address = "бул. Черни връх 40", Phone = "02 000 0004" },
                new Clinic { Id = 5, Name = "Кардиологична клиника", City = "София", Address = "ул. Оборище 12", Phone = "02 000 0005" }
            );
        }

        private static void SeedServices(ModelBuilder builder)
        {
            builder.Entity<Service>().HasData(
                new Service { Id = 1, Name = "Профилактичен преглед" },
                new Service { Id = 2, Name = "Ваксинация" },
                new Service { Id = 3, Name = "Обезпаразитяване" },
                new Service { Id = 4, Name = "Кастрация" },
                new Service { Id = 5, Name = "Поставяне на микрочип и паспорт" },
                new Service { Id = 6, Name = "Ехография" },
                new Service { Id = 7, Name = "Рентген" },
                new Service { Id = 8, Name = "Изследвания" },
                new Service { Id = 9, Name = "Друго" }
            );
        }
    }
}
