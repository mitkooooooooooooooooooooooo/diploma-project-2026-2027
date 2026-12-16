using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetDoc.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminDoctor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "admin-1", 0, "admin-1-concurrency", "doctor@vetdoc.bg", true, "Петър", "Петров", false, null, "DOCTOR@VETDOC.BG", "DOCTOR@VETDOC.BG", "AQAAAAIAAYagAAAAEDFoQPHRuaIetjN9Bz2Mav1vwWrL63ddMfaqx/11NoZ8qzkKmqMPE3ngRr0YR3PC1g==", null, false, "admin-1-security", false, "doctor@vetdoc.bg" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "1", "admin-1" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "1", "admin-1" });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-1");
        }
    }
}
