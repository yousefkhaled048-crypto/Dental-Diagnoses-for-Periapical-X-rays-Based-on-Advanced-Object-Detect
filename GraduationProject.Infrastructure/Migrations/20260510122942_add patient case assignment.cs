using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GraduationProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addpatientcaseassignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PatientCaseAssignment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    StudentDoctorId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientCaseAssignment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientCaseAssignment_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientCaseAssignment_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientCaseAssignment_StudentDoctors_StudentDoctorId",
                        column: x => x.StudentDoctorId,
                        principalTable: "StudentDoctors",
                        principalColumn: "StudentDoctorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientCaseAssignment_DoctorId",
                table: "PatientCaseAssignment",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientCaseAssignment_PatientId",
                table: "PatientCaseAssignment",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientCaseAssignment_StudentDoctorId",
                table: "PatientCaseAssignment",
                column: "StudentDoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PatientCaseAssignment");
        }
    }
}
