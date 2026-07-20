using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradinProJournal.Migrations
{
    /// <inheritdoc />
    public partial class FinalPhase12TradeFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConfidenceLevel",
                table: "Trades");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ConfidenceLevel",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
