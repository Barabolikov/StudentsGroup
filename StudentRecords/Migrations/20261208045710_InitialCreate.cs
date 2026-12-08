using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentRecords.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Course = table.Column<int>(type: "int", nullable: false),
                    Curator = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    BirthDate = table.Column<DateTime>(type: "date", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    AverageGrade = table.Column<double>(type: "float", nullable: false),
                    Scholarship = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Groups",
                columns: new[] { "Id", "Code", "Course", "Curator", "Specialty" },
                values: new object[,]
                {
                    { 1, "КН-31", 3, "Петренко О. В.", "Комп'ютерні науки" },
                    { 2, "КН-32", 3, "Іваненко Н. С.", "Комп'ютерні науки" },
                    { 3, "ІПЗ-21", 2, "Сидоренко М. П.", "Інженерія програмного забезпечення" },
                    { 4, "КІ-11", 1, "Гончаренко Т. А.", "Комп'ютерна інженерія" },
                    { 5, "КБ-41", 4, "Литвиненко В. І.", "Кібербезпека" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "AverageGrade", "BirthDate", "Email", "FirstName", "GroupId", "IsActive", "LastName", "Phone", "Scholarship" },
                values: new object[,]
                {
                    { 1, 4.5999999999999996, new DateTime(2007, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "andrii@college.ua", "Андрій", 1, true, "Бондаренко", "+380501112233", 2000m },
                    { 2, 4.9000000000000004, new DateTime(2006, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "olena@college.ua", "Олена", 1, true, "Шевченко", "+380672223344", 2500m },
                    { 3, 3.7999999999999998, new DateTime(2007, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "maksym@college.ua", "Максим", 1, true, "Коваленко", "+380933334455", 0m },
                    { 4, 4.2000000000000002, new DateTime(2007, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "iryna@college.ua", "Ірина", 2, true, "Мельник", null, 1500m },
                    { 5, 3.1000000000000001, new DateTime(2006, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "dmytro@college.ua", "Дмитро", 2, false, "Ткаченко", "+380975556677", 0m },
                    { 6, 4.7000000000000002, new DateTime(2007, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "sofiia@college.ua", "Софія", 3, true, "Кравченко", "+380506667788", 2000m },
                    { 7, 4.0, new DateTime(2006, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "vlad@college.ua", "Владислав", 3, true, "Олійник", "+380637778899", 1500m },
                    { 8, 3.6000000000000001, new DateTime(2008, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "mariia@college.ua", "Марія", 4, true, "Савченко", "+380688889900", 0m },
                    { 9, 4.5, new DateTime(2008, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "taras@college.ua", "Тарас", 4, true, "Руденко", "+380661234567", 1500m },
                    { 10, 4.2999999999999998, new DateTime(2005, 8, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "kateryna@college.ua", "Катерина", 5, true, "Лисенко", "+380991239876", 1500m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Groups_Code",
                table: "Groups",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_Email",
                table: "Students",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_GroupId",
                table: "Students",
                column: "GroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Groups");
        }
    }
}
