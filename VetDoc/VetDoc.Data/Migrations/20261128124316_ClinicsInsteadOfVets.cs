using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VetDoc.Migrations
{
    /// <inheritdoc />
    public partial class ClinicsInsteadOfVets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Vets_VetId",
                table: "Appointments");

            migrationBuilder.DropTable(
                name: "Vets");

            migrationBuilder.RenameColumn(
                name: "VetId",
                table: "Appointments",
                newName: "ClinicId");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_VetId_StartTime",
                table: "Appointments",
                newName: "IX_Appointments_ClinicId_StartTime");

            migrationBuilder.AddColumn<double>(
                name: "Weight",
                table: "Pets",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Phone" },
                values: new object[] { "Многопрофилна клиника", "02 000 0001" });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Address", "City", "Name", "Phone" },
                values: new object[] { "бул. България 22", "София", "Дерматологична клиника", "02 000 0002" });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Address", "City", "Name", "Phone" },
                values: new object[] { "ул. Граф Игнатиев 8", "София", "Ортопедична клиника", "02 000 0003" });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Address", "City", "Name", "Phone" },
                values: new object[] { "бул. Черни връх 40", "София", "Очна клиника", "02 000 0004" });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Address", "City", "Name", "Phone" },
                values: new object[] { "ул. Оборище 12", "София", "Кардиологична клиника", "02 000 0005" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Друго");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Clinics_ClinicId",
                table: "Appointments",
                column: "ClinicId",
                principalTable: "Clinics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Clinics_ClinicId",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "Pets");

            migrationBuilder.RenameColumn(
                name: "ClinicId",
                table: "Appointments",
                newName: "VetId");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_ClinicId_StartTime",
                table: "Appointments",
                newName: "IX_Appointments_VetId_StartTime");

            migrationBuilder.CreateTable(
                name: "Vets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClinicId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AnimalTypes = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WorkEnd = table.Column<TimeSpan>(type: "time", nullable: false),
                    WorkStart = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vets_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vets_Clinics_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "Clinics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Phone" },
                values: new object[] { "Ветклиника Здраве", "0888100100" });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Address", "City", "Name", "Phone" },
                values: new object[] { "бул. Марица 22", "Пловдив", "Ветклиника Лапичка", "0888200200" });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Address", "City", "Name", "Phone" },
                values: new object[] { "ул. Приморска 8", "Варна", "Ветклиника Морско", "0888300300" });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Address", "City", "Name", "Phone" },
                values: new object[] { "ул. Александровска 40", "Бургас", "Ветклиника Св. Франциск", "0888400400" });

            migrationBuilder.UpdateData(
                table: "Clinics",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Address", "City", "Name", "Phone" },
                values: new object[] { "ул. Борисова 12", "Русе", "Ветклиника Дунав", "0888500500" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Консултация");

            migrationBuilder.InsertData(
                table: "Vets",
                columns: new[] { "Id", "AnimalTypes", "ClinicId", "FirstName", "LastName", "Specialty", "UserId", "WorkEnd", "WorkStart" },
                values: new object[,]
                {
                    { 1, "Кучета, Котки", 1, "Иван", "Петров", "Обща медицина", null, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 2, "Кучета, Котки", 1, "Мария", "Георгиева", "Хирургия", null, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 10, 0, 0, 0) },
                    { 3, "Кучета, Котки", 2, "Георги", "Димитров", "Дерматология", null, new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) },
                    { 4, "Птици, Гризачи, Влечуги", 3, "Елена", "Николова", "Екзотични животни", null, new TimeSpan(0, 19, 0, 0, 0), new TimeSpan(0, 11, 0, 0, 0) },
                    { 5, "Кучета, Котки, Зайци", 4, "Петър", "Стоянов", "Обща медицина", null, new TimeSpan(0, 16, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 6, "Кучета, Котки", 5, "Десислава", "Иванова", "Дентална медицина", null, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vets_ClinicId",
                table: "Vets",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_Vets_UserId",
                table: "Vets",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Vets_VetId",
                table: "Appointments",
                column: "VetId",
                principalTable: "Vets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
