using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WheelInspect.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInspectionReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Outcome",
                table: "Inspections",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReviewedByUserId",
                table: "Inspections",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Outcome",
                table: "Inspections");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId",
                table: "Inspections");
        }
    }
}
