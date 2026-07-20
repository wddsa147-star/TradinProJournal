using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradinProJournal.Migrations
{
    /// <inheritdoc />
    public partial class FixDatabaseColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TradeDate",
                table: "Trades",
                newName: "RMultiple");

            migrationBuilder.RenameColumn(
                name: "ScreenshotPath",
                table: "Trades",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "ProfitLoss",
                table: "Trades",
                newName: "WinRateContribution");

            migrationBuilder.RenameColumn(
                name: "Pair",
                table: "Trades",
                newName: "InstrumentType");

            migrationBuilder.RenameColumn(
                name: "Direction",
                table: "Trades",
                newName: "Side");

            migrationBuilder.AlterColumn<decimal>(
                name: "TakeProfit",
                table: "Trades",
                type: "decimal(18,8)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AlterColumn<decimal>(
                name: "Swap",
                table: "Trades",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AlterColumn<decimal>(
                name: "StopLoss",
                table: "Trades",
                type: "decimal(18,8)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AlterColumn<decimal>(
                name: "RiskPercent",
                table: "Trades",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AlterColumn<decimal>(
                name: "RRRatio",
                table: "Trades",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Trades",
                type: "TEXT",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<decimal>(
                name: "LotSize",
                table: "Trades",
                type: "decimal(18,4)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AlterColumn<decimal>(
                name: "ExitPrice",
                table: "Trades",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AlterColumn<decimal>(
                name: "EntryPrice",
                table: "Trades",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AlterColumn<decimal>(
                name: "Commission",
                table: "Trades",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.AddColumn<string>(
                name: "AIAnalysis",
                table: "Trades",
                type: "TEXT",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AIComment",
                table: "Trades",
                type: "TEXT",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AIRecommendationApplied",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "AIRecommendations",
                table: "Trades",
                type: "TEXT",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AIReviewed",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "AIScore",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "AccountBalance",
                table: "Trades",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "AccountName",
                table: "Trades",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AccountRiskAmount",
                table: "Trades",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "AccountType",
                table: "Trades",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Broker",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ChartAfter",
                table: "Trades",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChartBefore",
                table: "Trades",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                table: "Trades",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ConfidenceLevel",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Trades",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DisciplineRating",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "EmotionAfter",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmotionBefore",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmotionDuring",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EntryDate",
                table: "Trades",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "EntryReason",
                table: "Trades",
                type: "TEXT",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryScreenshot",
                table: "Trades",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EntryTime",
                table: "Trades",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EntryValue",
                table: "Trades",
                type: "decimal(18,8)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Exchange",
                table: "Trades",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExitDate",
                table: "Trades",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExitReason",
                table: "Trades",
                type: "TEXT",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExitScreenshot",
                table: "Trades",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExitTime",
                table: "Trades",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExitValue",
                table: "Trades",
                type: "decimal(18,8)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ExtraScreenshot1",
                table: "Trades",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExtraScreenshot2",
                table: "Trades",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Fees",
                table: "Trades",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FilledQuantity",
                table: "Trades",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "GrossProfitLoss",
                table: "Trades",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<double>(
                name: "HoldingHours",
                table: "Trades",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "HoldingMinutes",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Industry",
                table: "Trades",
                type: "TEXT",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFavorite",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LessonsLearned",
                table: "Trades",
                type: "TEXT",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MarketCondition",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Mistakes",
                table: "Trades",
                type: "TEXT",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NetProfitLoss",
                table: "Trades",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "NewsImpact",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Playbook",
                table: "Trades",
                type: "TEXT",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositionType",
                table: "Trades",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Quantity",
                table: "Trades",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Result",
                table: "Trades",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RiskAmount",
                table: "Trades",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RiskRewardRatio",
                table: "Trades",
                type: "decimal(18,8)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Sector",
                table: "Trades",
                type: "TEXT",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Session",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Setup",
                table: "Trades",
                type: "TEXT",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Strategy",
                table: "Trades",
                type: "TEXT",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StressLevel",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Symbol",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "Trades",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TimeFrame",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TradeId",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TradePlan",
                table: "Trades",
                type: "TEXT",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TradeResult",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TradeScore",
                table: "Trades",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TradeStatus",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Trend",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Trades",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Volatility",
                table: "Trades",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ProfileImage",
                table: "AspNetUsers",
                type: "TEXT",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "PreferredMarket",
                table: "AspNetUsers",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "AspNetUsers",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Country",
                table: "AspNetUsers",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<decimal>(
                name: "DefaultRiskPercent",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLoginAt",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserSettingsId",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AIReviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    TradeId = table.Column<int>(type: "INTEGER", nullable: false),
                    TradingScore = table.Column<int>(type: "INTEGER", nullable: false),
                    RiskScore = table.Column<int>(type: "INTEGER", nullable: false),
                    PsychologyScore = table.Column<int>(type: "INTEGER", nullable: false),
                    StrategyScore = table.Column<int>(type: "INTEGER", nullable: false),
                    MarketAnalysis = table.Column<string>(type: "TEXT", nullable: true),
                    EntryAnalysis = table.Column<string>(type: "TEXT", nullable: true),
                    ExitAnalysis = table.Column<string>(type: "TEXT", nullable: true),
                    RiskAnalysis = table.Column<string>(type: "TEXT", nullable: true),
                    PsychologyAnalysis = table.Column<string>(type: "TEXT", nullable: true),
                    MistakesFound = table.Column<string>(type: "TEXT", nullable: true),
                    RepeatedMistakes = table.Column<string>(type: "TEXT", nullable: true),
                    RiskMistakes = table.Column<string>(type: "TEXT", nullable: true),
                    PsychologyMistakes = table.Column<string>(type: "TEXT", nullable: true),
                    ImprovementSuggestions = table.Column<string>(type: "TEXT", nullable: true),
                    NextTradeAdvice = table.Column<string>(type: "TEXT", nullable: true),
                    LearningPoints = table.Column<string>(type: "TEXT", nullable: true),
                    ActionPlan = table.Column<string>(type: "TEXT", nullable: true),
                    AIModel = table.Column<string>(type: "TEXT", nullable: true),
                    IsReviewed = table.Column<bool>(type: "INTEGER", nullable: false),
                    ReviewedDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WasHelpful = table.Column<bool>(type: "INTEGER", nullable: false),
                    UserFeedback = table.Column<string>(type: "TEXT", nullable: true),
                    ApplicationUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AIReviews_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AIReviews_Trades_TradeId",
                        column: x => x.TradeId,
                        principalTable: "Trades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Message = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    IsRead = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsImportant = table.Column<bool>(type: "INTEGER", nullable: false),
                    Link = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ApplicationUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TradeImage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TradeId = table.Column<int>(type: "INTEGER", nullable: false),
                    ImagePath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeImage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TradeImage_Trades_TradeId",
                        column: x => x.TradeId,
                        principalTable: "Trades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TradeNote",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TradeId = table.Column<int>(type: "INTEGER", nullable: false),
                    Note = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeNote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TradeNote_Trades_TradeId",
                        column: x => x.TradeId,
                        principalTable: "Trades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TradeTag",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TradeId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeTag", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TradeTag_Trades_TradeId",
                        column: x => x.TradeId,
                        principalTable: "Trades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    Theme = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Language = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Currency = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    TimeZone = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DefaultMarket = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DefaultAccount = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DefaultRiskPercent = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DefaultAccountBalance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AutoCalculateRisk = table.Column<bool>(type: "INTEGER", nullable: false),
                    EnableNotifications = table.Column<bool>(type: "INTEGER", nullable: false),
                    DailyReminder = table.Column<bool>(type: "INTEGER", nullable: false),
                    WeeklyReviewReminder = table.Column<bool>(type: "INTEGER", nullable: false),
                    TradeReviewReminder = table.Column<bool>(type: "INTEGER", nullable: false),
                    AutoBackup = table.Column<bool>(type: "INTEGER", nullable: false),
                    BackupFrequencyDays = table.Column<int>(type: "INTEGER", nullable: false),
                    BackupLocation = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ShowProfitLoss = table.Column<bool>(type: "INTEGER", nullable: false),
                    ShowCharts = table.Column<bool>(type: "INTEGER", nullable: false),
                    CompactView = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSettings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_Email",
                table: "AspNetUsers",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_UserSettingsId",
                table: "AspNetUsers",
                column: "UserSettingsId");

            migrationBuilder.CreateIndex(
                name: "IX_AIReviews_ApplicationUserId",
                table: "AIReviews",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AIReviews_TradeId",
                table: "AIReviews",
                column: "TradeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ApplicationUserId",
                table: "Notifications",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TradeImage_TradeId",
                table: "TradeImage",
                column: "TradeId");

            migrationBuilder.CreateIndex(
                name: "IX_TradeNote_TradeId",
                table: "TradeNote",
                column: "TradeId");

            migrationBuilder.CreateIndex(
                name: "IX_TradeTag_TradeId",
                table: "TradeTag",
                column: "TradeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSettings_UserId",
                table: "UserSettings",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_UserSettings_UserSettingsId",
                table: "AspNetUsers",
                column: "UserSettingsId",
                principalTable: "UserSettings",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_UserSettings_UserSettingsId",
                table: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "AIReviews");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "TradeImage");

            migrationBuilder.DropTable(
                name: "TradeNote");

            migrationBuilder.DropTable(
                name: "TradeTag");

            migrationBuilder.DropTable(
                name: "UserSettings");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_Email",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_UserSettingsId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "AIAnalysis",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "AIComment",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "AIRecommendationApplied",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "AIRecommendations",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "AIReviewed",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "AIScore",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "AccountBalance",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "AccountName",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "AccountRiskAmount",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "AccountType",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Broker",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ChartAfter",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ChartBefore",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ConfidenceLevel",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "DisciplineRating",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "EmotionAfter",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "EmotionBefore",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "EmotionDuring",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "EntryDate",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "EntryReason",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "EntryScreenshot",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "EntryTime",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "EntryValue",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Exchange",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ExitDate",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ExitReason",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ExitScreenshot",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ExitTime",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ExitValue",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ExtraScreenshot1",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ExtraScreenshot2",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Fees",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "FilledQuantity",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "GrossProfitLoss",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "HoldingHours",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "HoldingMinutes",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Industry",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "IsFavorite",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "LessonsLearned",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "MarketCondition",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Mistakes",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "NetProfitLoss",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "NewsImpact",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Playbook",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "PositionType",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Result",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "RiskAmount",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "RiskRewardRatio",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Sector",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Session",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Setup",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Strategy",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "StressLevel",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Symbol",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "TimeFrame",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "TradeId",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "TradePlan",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "TradeResult",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "TradeScore",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "TradeStatus",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Trend",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "Volatility",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "DefaultRiskPercent",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastLoginAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "UserSettingsId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "WinRateContribution",
                table: "Trades",
                newName: "ProfitLoss");

            migrationBuilder.RenameColumn(
                name: "Side",
                table: "Trades",
                newName: "Direction");

            migrationBuilder.RenameColumn(
                name: "RMultiple",
                table: "Trades",
                newName: "TradeDate");

            migrationBuilder.RenameColumn(
                name: "InstrumentType",
                table: "Trades",
                newName: "Pair");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "Trades",
                newName: "ScreenshotPath");

            migrationBuilder.AlterColumn<double>(
                name: "TakeProfit",
                table: "Trades",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)");

            migrationBuilder.AlterColumn<double>(
                name: "Swap",
                table: "Trades",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<double>(
                name: "StopLoss",
                table: "Trades",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)");

            migrationBuilder.AlterColumn<double>(
                name: "RiskPercent",
                table: "Trades",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<double>(
                name: "RRRatio",
                table: "Trades",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Trades",
                type: "TEXT",
                maxLength: 2000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "LotSize",
                table: "Trades",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)");

            migrationBuilder.AlterColumn<double>(
                name: "ExitPrice",
                table: "Trades",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)",
                oldPrecision: 18,
                oldScale: 8);

            migrationBuilder.AlterColumn<double>(
                name: "EntryPrice",
                table: "Trades",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)",
                oldPrecision: 18,
                oldScale: 8);

            migrationBuilder.AlterColumn<double>(
                name: "Commission",
                table: "Trades",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "ProfileImage",
                table: "AspNetUsers",
                type: "TEXT",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PreferredMarket",
                table: "AspNetUsers",
                type: "TEXT",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "AspNetUsers",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Country",
                table: "AspNetUsers",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
