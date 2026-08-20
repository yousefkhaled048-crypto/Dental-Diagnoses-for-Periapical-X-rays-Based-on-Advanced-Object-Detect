using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GraduationProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addaimodel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AIModels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeployedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Accuracy = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Precision = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Recall = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    F1Score = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIModels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AIModelTrainingDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DatasetName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalImages = table.Column<int>(type: "int", nullable: false),
                    Epochs = table.Column<int>(type: "int", nullable: false),
                    BatchSize = table.Column<int>(type: "int", nullable: false),
                    LearningRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Optimizer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrainingTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GPUUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AIModelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIModelTrainingDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AIModelTrainingDetails_AIModels_AIModelId",
                        column: x => x.AIModelId,
                        principalTable: "AIModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AIModelTrainingDetails_AIModelId",
                table: "AIModelTrainingDetails",
                column: "AIModelId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AIModelTrainingDetails");

            migrationBuilder.DropTable(
                name: "AIModels");
        }
    }
}
