using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GraduationProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class thirddayofeid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConfidenceScore",
                table: "AI_Reports");

            migrationBuilder.RenameColumn(
                name: "PredictionResult",
                table: "AI_Reports",
                newName: "Summary");

            migrationBuilder.AddColumn<string>(
                name: "AnnotatedImageUrl",
                table: "Scans",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ScanDetections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScanId = table.Column<int>(type: "int", nullable: false),
                    ClassName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Confidence = table.Column<double>(type: "float", nullable: false),
                    X1 = table.Column<double>(type: "float", nullable: false),
                    Y1 = table.Column<double>(type: "float", nullable: false),
                    X2 = table.Column<double>(type: "float", nullable: false),
                    Y2 = table.Column<double>(type: "float", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScanDetections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScanDetections_Scans_ScanId",
                        column: x => x.ScanId,
                        principalTable: "Scans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScanDetections_ScanId",
                table: "ScanDetections",
                column: "ScanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScanDetections");

            migrationBuilder.DropColumn(
                name: "AnnotatedImageUrl",
                table: "Scans");

            migrationBuilder.RenameColumn(
                name: "Summary",
                table: "AI_Reports",
                newName: "PredictionResult");

            migrationBuilder.AddColumn<double>(
                name: "ConfidenceScore",
                table: "AI_Reports",
                type: "float",
                nullable: true);
        }
    }
}
