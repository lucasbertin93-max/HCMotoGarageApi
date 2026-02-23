using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HCMotoGarage.API.Migrations
{
    /// <inheritdoc />
    public partial class AddVehicleModelYear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "model_year",
                table: "vehicles",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "model_year",
                table: "vehicles");
        }
    }
}
