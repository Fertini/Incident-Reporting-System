using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecureIncidentReportingSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddEvidenceDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Evidence",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Evidence");
        }
    }
}
