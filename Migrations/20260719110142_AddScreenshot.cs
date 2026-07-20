using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradinProJournal.Migrations
{
    /// <inheritdoc />
    public partial class AddScreenshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ScreenshotPath",
                table: "Trades",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ScreenshotPath",
                table: "Trades");
        }
    }
}
