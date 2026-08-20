using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GraduationProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addnewpropertyinmedicalrecord21 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_StudentDoctors_StudentDoctorId",
                table: "TrainingSessions");

            migrationBuilder.DropColumn(
                name: "AttendanceStatus",
                table: "TrainingSessions");

            migrationBuilder.DropColumn(
                name: "EvaluationScore",
                table: "TrainingSessions");

            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "TrainingSessions");

            migrationBuilder.AlterColumn<int>(
                name: "StudentDoctorId",
                table: "TrainingSessions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "TrainingSessionAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainingSessionId = table.Column<int>(type: "int", nullable: false),
                    StudentDoctorId = table.Column<int>(type: "int", nullable: false),
                    AttendanceStatus = table.Column<int>(type: "int", nullable: false),
                    MarkedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EvaluationScore = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingSessionAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingSessionAssignments_StudentDoctors_StudentDoctorId",
                        column: x => x.StudentDoctorId,
                        principalTable: "StudentDoctors",
                        principalColumn: "StudentDoctorId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrainingSessionAssignments_TrainingSessions_TrainingSessionId",
                        column: x => x.TrainingSessionId,
                        principalTable: "TrainingSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessionAssignments_StudentDoctorId",
                table: "TrainingSessionAssignments",
                column: "StudentDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessionAssignments_TrainingSessionId",
                table: "TrainingSessionAssignments",
                column: "TrainingSessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_StudentDoctors_StudentDoctorId",
                table: "TrainingSessions",
                column: "StudentDoctorId",
                principalTable: "StudentDoctors",
                principalColumn: "StudentDoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_StudentDoctors_StudentDoctorId",
                table: "TrainingSessions");

            migrationBuilder.DropTable(
                name: "TrainingSessionAssignments");

            migrationBuilder.AlterColumn<int>(
                name: "StudentDoctorId",
                table: "TrainingSessions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AttendanceStatus",
                table: "TrainingSessions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EvaluationScore",
                table: "TrainingSessions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "TrainingSessions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_StudentDoctors_StudentDoctorId",
                table: "TrainingSessions",
                column: "StudentDoctorId",
                principalTable: "StudentDoctors",
                principalColumn: "StudentDoctorId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
