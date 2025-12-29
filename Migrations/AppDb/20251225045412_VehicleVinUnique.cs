using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResoluteAutoWorks.Migrations.AppDb
{
    /// <inheritdoc />
    public partial class VehicleVinUnique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_Vin",
                table: "Vehicles",
                column: "Vin",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Vehicles_Vin",
                table: "Vehicles");
        }
    }
}
