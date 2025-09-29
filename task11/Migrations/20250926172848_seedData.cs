using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace task11.Migrations
{
    /// <inheritdoc />
    public partial class seedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Specializations",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Cardiology" },
                    { 2, "Dermatology" },
                    { 3, "Neurology" }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Img", "Name", "SpecializationId" },
                values: new object[,]
                {
                    { 1, "ahmed.png", "Dr. Ahmed Ali", 1 },
                    { 2, "sara.png", "Dr. Sara Hassan", 2 },
                    { 3, "omar.png", "Dr. Omar Youssef", 3 }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "AppointmentDate", "AppointmentTime", "DoctorId", "PName" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 27, 0, 0, 0, 0, DateTimeKind.Local), new TimeOnly(10, 30, 0), 1, "Mohamed Mostafa" },
                    { 2, new DateTime(2025, 9, 28, 0, 0, 0, 0, DateTimeKind.Local), new TimeOnly(12, 0, 0), 2, "Fatma Adel" },
                    { 3, new DateTime(2025, 9, 29, 0, 0, 0, 0, DateTimeKind.Local), new TimeOnly(15, 45, 0), 3, "Khaled Mahmoud" },
                    { 4, new DateTime(2025, 9, 27, 0, 0, 0, 0, DateTimeKind.Local), new TimeOnly(11, 15, 0), 1, "Nour Ali" },
                    { 5, new DateTime(2025, 9, 30, 0, 0, 0, 0, DateTimeKind.Local), new TimeOnly(9, 0, 0), 2, "Hana Samir" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Specializations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Specializations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Specializations",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
