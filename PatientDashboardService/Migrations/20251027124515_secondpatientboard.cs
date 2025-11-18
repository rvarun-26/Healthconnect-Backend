using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatientDashboardService.Migrations
{
    /// <inheritdoc />
    public partial class secondpatientboard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Consultation",
                table: "PatientAppointments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Consultation",
                table: "PatientAppointments",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
