using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradinProJournal.Migrations
{
    /// <inheritdoc />
    public partial class FixTradeModelPhase12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountRiskAmount",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "RRRatio",
                table: "Trades");

            migrationBuilder.AlterColumn<decimal>(
                name: "RMultiple",
                table: "Trades",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "RMultiple",
                table: "Trades",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "AccountRiskAmount",
                table: "Trades",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RRRatio",
                table: "Trades",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
