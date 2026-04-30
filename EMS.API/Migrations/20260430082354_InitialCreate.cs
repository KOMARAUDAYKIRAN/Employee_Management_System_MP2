using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EMS.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    JoinDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedAt", "Department", "Designation", "Email", "FirstName", "JoinDate", "LastName", "Phone", "Salary", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5018), "IT", "Developer", "uday@gmail.com", "Uday", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kiran", "", 50000m, "Active", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5019) },
                    { 2, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5035), "HR", "Manager", "kalyani@gmail.com", "Kalyani", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rao", "", 45000m, "Inactive", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5036) },
                    { 3, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5038), "IT", "Tester", "ravi@gmail.com", "Ravi", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kumar", "", 55000m, "Active", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5039) },
                    { 4, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5041), "Finance", "Accountant", "sita@gmail.com", "Sita", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Devi", "", 60000m, "Inactive", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5041) },
                    { 5, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5043), "MARKETING", "Executive", "arjun@gmail.com", "Arjun", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Reddy", "", 52000m, "Active", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5043) },
                    { 6, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5045), "HR", "HR Executive", "priya@gmail.com", "Priya", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sharma", "", 48000m, "Inactive", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5045) },
                    { 7, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5046), "Finance", "Consultant", "kiran@gmail.com", "Kiran", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Varma", "", 62000m, "Active", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5047) },
                    { 8, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5048), "SALES", "Sales Executive", "meena@gmail.com", "Meena", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Iyer", "", 53000m, "Active", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5048) },
                    { 9, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5050), "SALES", "Sales Associate", "rahul@gmail.com", "Rahul", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Das", "", 47000m, "Inactive", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5050) },
                    { 10, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5052), "Finance", "Analyst", "anjali@gmail.com", "Anjali", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mehta", "", 61000m, "Active", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5052) },
                    { 11, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5054), "IT", "Team Lead", "vikram@gmail.com", "Vikram", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Singh", "", 58000m, "Active", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5055) },
                    { 12, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5056), "MARKETING", "Coordinator", "pooja@gmail.com", "Pooja", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nair", "", 46000m, "Inactive", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5056) },
                    { 13, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5066), "Finance", "Manager", "deepak@gmail.com", "Deepak", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Yadav", "", 64000m, "Active", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5066) },
                    { 14, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5068), "IT", "Developer", "sneha@gmail.com", "Sneha", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patel", "", 51000m, "Active", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5068) },
                    { 15, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5070), "HR", "Executive", "ajay@gmail.com", "Ajay", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gupta", "", 49000m, "Inactive", new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(5070) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(4696), "$2a$11$f9JHDePctEWHjAMQz4oeZuypYZU/WAMMJxHc.SsNzaIlD4hoeWbKa", "Admin", "admin" },
                    { 2, new DateTime(2026, 4, 30, 8, 23, 51, 229, DateTimeKind.Utc).AddTicks(4701), "$2a$11$C.tlma4g6Ay.bUmEo8f3ueFJfNv7wtSFSV3D/jPBrYE7H/8buEG6G", "Viewer", "viewer" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
