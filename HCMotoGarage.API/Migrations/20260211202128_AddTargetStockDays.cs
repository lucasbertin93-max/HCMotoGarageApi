using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HCMotoGarage.API.Migrations
{
    /// <inheritdoc />
    public partial class AddTargetStockDays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "target_stock_days",
                table: "products",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "target_stock_days",
                table: "products");
        }
    }
}
