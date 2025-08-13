using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagementwithPGS.Migrations
{
    /// <inheritdoc />
    public partial class thirdmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Designations",
                newName: "Designation_Id");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Departments",
                newName: "Department_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Designation_Id",
                table: "Designations",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "Department_Id",
                table: "Departments",
                newName: "Id");
        }
    }
}
