using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WheelInspect.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ExtendWheelDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AspectRatio",
                table: "Wheels",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DotCode",
                table: "Wheels",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LoadIndex",
                table: "Wheels",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Position",
                table: "Wheels",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RimDiameterInches",
                table: "Wheels",
                type: "decimal(3,1)",
                precision: 3,
                scale: 1,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Season",
                table: "Wheels",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SerialNumber",
                table: "Wheels",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpeedRating",
                table: "Wheels",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StorageLocation",
                table: "Wheels",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TireBrand",
                table: "Wheels",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TireModel",
                table: "Wheels",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WidthMm",
                table: "Wheels",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wheels_Reference",
                table: "Wheels",
                column: "Reference");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Wheels_Reference",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "AspectRatio",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "DotCode",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "LoadIndex",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "Position",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "RimDiameterInches",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "Season",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "SerialNumber",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "SpeedRating",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "StorageLocation",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "TireBrand",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "TireModel",
                table: "Wheels");

            migrationBuilder.DropColumn(
                name: "WidthMm",
                table: "Wheels");
        }
    }
}
