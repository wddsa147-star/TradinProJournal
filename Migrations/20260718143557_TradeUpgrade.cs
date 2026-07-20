using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradinProJournal.Migrations
{
    /// <inheritdoc />
    public partial class TradeUpgrade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Commission",
                table: "Trades",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "Market",
                table: "Trades",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "RRRatio",
                table: "Trades",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "RiskPercent",
                table: "Trades",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "StopLoss",
                table: "Trades",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Swap",
                table: "Trades",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "TakeProfit",
                table: "Trades",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Commission",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Market",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "RRRatio",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "RiskPercent",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "StopLoss",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Swap",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "TakeProfit",
                table: "Trades");
        }
    }
}
