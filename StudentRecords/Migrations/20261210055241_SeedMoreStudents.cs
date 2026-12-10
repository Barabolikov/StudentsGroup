using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentRecords.Migrations
{
    /// <inheritdoc />
    public partial class SeedMoreStudents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "AverageGrade", "BirthDate", "CreatedAt", "Email", "FirstName", "GroupId", "IsActive", "LastName", "Phone", "Scholarship" },
                values: new object[,]
                {
                    { 11, 3.8999999999999999, new DateTime(2007, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), "bohdan@college.ua", "Богдан", 2, true, "Поліщук", "+380502345678", 0m },
                    { 12, 4.7999999999999998, new DateTime(2006, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), "anna@college.ua", "Анна", 3, true, "Гриценко", "+380673456789", 2500m },
                    { 13, 3.3999999999999999, new DateTime(2008, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), "yevhen@college.ua", "Євген", 4, true, "Мороз", null, 0m },
                    { 14, 4.0999999999999996, new DateTime(2005, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), "yuliia@college.ua", "Юлія", 5, true, "Павленко", "+380934567890", 1500m },
                    { 15, 2.8999999999999999, new DateTime(2005, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), "nazar@college.ua", "Назар", 5, false, "Білоус", "+380965678901", 0m },
                    { 16, 4.4000000000000004, new DateTime(2007, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), "viktoriia@college.ua", "Вікторія", 1, true, "Кузьменко", "+380506789012", 1500m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16);
        }
    }
}
