using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GraduationProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateAttendanceStatusintrainngsession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CaseStudies_StudentDoctors_StudentDoctorId",
                table: "CaseStudies");

            migrationBuilder.DropIndex(
                name: "IX_CaseStudies_StudentDoctorId",
                table: "CaseStudies");

            migrationBuilder.DropColumn(
                name: "IsViewed",
                table: "CaseStudies");

            migrationBuilder.DropColumn(
                name: "StudentDoctorId",
                table: "CaseStudies");

            migrationBuilder.DropColumn(
                name: "ViewedAt",
                table: "CaseStudies");

            migrationBuilder.CreateTable(
                name: "CaseStudyViews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseStudyId = table.Column<int>(type: "int", nullable: false),
                    StudentDoctorId = table.Column<int>(type: "int", nullable: false),
                    ViewedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseStudyViews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseStudyViews_CaseStudies_CaseStudyId",
                        column: x => x.CaseStudyId,
                        principalTable: "CaseStudies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseStudyViews_StudentDoctors_StudentDoctorId",
                        column: x => x.StudentDoctorId,
                        principalTable: "StudentDoctors",
                        principalColumn: "StudentDoctorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrainingSessionViews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainingSessionId = table.Column<int>(type: "int", nullable: false),
                    StudentDoctorId = table.Column<int>(type: "int", nullable: false),
                    ViewedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingSessionViews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingSessionViews_StudentDoctors_StudentDoctorId",
                        column: x => x.StudentDoctorId,
                        principalTable: "StudentDoctors",
                        principalColumn: "StudentDoctorId");
                    table.ForeignKey(
                        name: "FK_TrainingSessionViews_TrainingSessions_TrainingSessionId",
                        column: x => x.TrainingSessionId,
                        principalTable: "TrainingSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CaseStudyViews_CaseStudyId",
                table: "CaseStudyViews",
                column: "CaseStudyId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseStudyViews_StudentDoctorId",
                table: "CaseStudyViews",
                column: "StudentDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessionViews_StudentDoctorId",
                table: "TrainingSessionViews",
                column: "StudentDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessionViews_TrainingSessionId",
                table: "TrainingSessionViews",
                column: "TrainingSessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CaseStudyViews");

            migrationBuilder.DropTable(
                name: "TrainingSessionViews");

            migrationBuilder.AddColumn<bool>(
                name: "IsViewed",
                table: "CaseStudies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "StudentDoctorId",
                table: "CaseStudies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ViewedAt",
                table: "CaseStudies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CaseStudies_StudentDoctorId",
                table: "CaseStudies",
                column: "StudentDoctorId");

            migrationBuilder.AddForeignKey(
                name: "FK_CaseStudies_StudentDoctors_StudentDoctorId",
                table: "CaseStudies",
                column: "StudentDoctorId",
                principalTable: "StudentDoctors",
                principalColumn: "StudentDoctorId");
        }
    }
}
