using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GraduationProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mondaypree : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StudentDoctorId",
                table: "Prescriptions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_StudentDoctorId",
                table: "Prescriptions",
                column: "StudentDoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Prescriptions_StudentDoctors_StudentDoctorId",
                table: "Prescriptions",
                column: "StudentDoctorId",
                principalTable: "StudentDoctors",
                principalColumn: "StudentDoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Prescriptions_StudentDoctors_StudentDoctorId",
                table: "Prescriptions");

            migrationBuilder.DropIndex(
                name: "IX_Prescriptions_StudentDoctorId",
                table: "Prescriptions");

            migrationBuilder.DropColumn(
                name: "StudentDoctorId",
                table: "Prescriptions");
        }
    }
}
