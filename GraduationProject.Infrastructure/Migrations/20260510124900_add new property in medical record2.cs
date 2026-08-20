using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GraduationProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addnewpropertyinmedicalrecord2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientCaseAssignment_Doctors_DoctorId",
                table: "PatientCaseAssignment");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientCaseAssignment_Patients_PatientId",
                table: "PatientCaseAssignment");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientCaseAssignment_StudentDoctors_StudentDoctorId",
                table: "PatientCaseAssignment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PatientCaseAssignment",
                table: "PatientCaseAssignment");

            migrationBuilder.RenameTable(
                name: "PatientCaseAssignment",
                newName: "PatientCaseAssignments");

            migrationBuilder.RenameIndex(
                name: "IX_PatientCaseAssignment_StudentDoctorId",
                table: "PatientCaseAssignments",
                newName: "IX_PatientCaseAssignments_StudentDoctorId");

            migrationBuilder.RenameIndex(
                name: "IX_PatientCaseAssignment_PatientId",
                table: "PatientCaseAssignments",
                newName: "IX_PatientCaseAssignments_PatientId");

            migrationBuilder.RenameIndex(
                name: "IX_PatientCaseAssignment_DoctorId",
                table: "PatientCaseAssignments",
                newName: "IX_PatientCaseAssignments_DoctorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PatientCaseAssignments",
                table: "PatientCaseAssignments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientCaseAssignments_Doctors_DoctorId",
                table: "PatientCaseAssignments",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "DoctorId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientCaseAssignments_Patients_PatientId",
                table: "PatientCaseAssignments",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "PatientId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientCaseAssignments_StudentDoctors_StudentDoctorId",
                table: "PatientCaseAssignments",
                column: "StudentDoctorId",
                principalTable: "StudentDoctors",
                principalColumn: "StudentDoctorId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientCaseAssignments_Doctors_DoctorId",
                table: "PatientCaseAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientCaseAssignments_Patients_PatientId",
                table: "PatientCaseAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientCaseAssignments_StudentDoctors_StudentDoctorId",
                table: "PatientCaseAssignments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PatientCaseAssignments",
                table: "PatientCaseAssignments");

            migrationBuilder.RenameTable(
                name: "PatientCaseAssignments",
                newName: "PatientCaseAssignment");

            migrationBuilder.RenameIndex(
                name: "IX_PatientCaseAssignments_StudentDoctorId",
                table: "PatientCaseAssignment",
                newName: "IX_PatientCaseAssignment_StudentDoctorId");

            migrationBuilder.RenameIndex(
                name: "IX_PatientCaseAssignments_PatientId",
                table: "PatientCaseAssignment",
                newName: "IX_PatientCaseAssignment_PatientId");

            migrationBuilder.RenameIndex(
                name: "IX_PatientCaseAssignments_DoctorId",
                table: "PatientCaseAssignment",
                newName: "IX_PatientCaseAssignment_DoctorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PatientCaseAssignment",
                table: "PatientCaseAssignment",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientCaseAssignment_Doctors_DoctorId",
                table: "PatientCaseAssignment",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "DoctorId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientCaseAssignment_Patients_PatientId",
                table: "PatientCaseAssignment",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "PatientId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientCaseAssignment_StudentDoctors_StudentDoctorId",
                table: "PatientCaseAssignment",
                column: "StudentDoctorId",
                principalTable: "StudentDoctors",
                principalColumn: "StudentDoctorId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
