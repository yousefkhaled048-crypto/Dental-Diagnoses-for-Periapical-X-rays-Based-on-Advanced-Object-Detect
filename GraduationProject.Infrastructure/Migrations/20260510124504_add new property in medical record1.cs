using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GraduationProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addnewpropertyinmedicalrecord1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReviewedByDoctor",
                table: "MedicalRecords");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "MedicalRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "MedicalRecords");

            migrationBuilder.AddColumn<bool>(
                name: "IsReviewedByDoctor",
                table: "MedicalRecords",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
