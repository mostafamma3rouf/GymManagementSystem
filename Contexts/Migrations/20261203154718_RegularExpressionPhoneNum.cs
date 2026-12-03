using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagementSystem.Contexts.Migrations
{
    /// <inheritdoc />
    public partial class RegularExpressionPhoneNum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "User_Phone_Check",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "User_Phone_Check1",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "User_Phone_Check",
                table: "Trainers",
                sql: "LEN(Phone) = 11 AND Phone LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");

            migrationBuilder.AddCheckConstraint(
                name: "User_Phone_Check1",
                table: "Members",
                sql: "LEN(Phone) = 11 AND Phone LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "User_Phone_Check",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "User_Phone_Check1",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "User_Phone_Check",
                table: "Trainers",
                sql: "LEN(Phone) = 11 AND Phone LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]");

            migrationBuilder.AddCheckConstraint(
                name: "User_Phone_Check1",
                table: "Members",
                sql: "LEN(Phone) = 11 AND Phone LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]");
        }
    }
}
