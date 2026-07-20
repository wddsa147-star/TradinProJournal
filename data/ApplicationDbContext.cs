using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TradinProJournal.Models;

namespace TradinProJournal.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
public DbSet<Notification> Notifications { get; set; }


        // ==================================================
        // PHASE 2
        // TRADING JOURNAL CORE
        // ==================================================

        public DbSet<Trade> Trades { get; set; } = default!;



        // ==================================================
        // PHASE 9
        // AI COACH
        // ==================================================

        public DbSet<AIReview> AIReviews { get; set; } = default!;



        // ==================================================
        // PHASE 10
        // USER SETTINGS
        // ==================================================

        public DbSet<UserSettings> UserSettings { get; set; } = default!;



        // ==================================================
        // PHASE 11
        // NOTIFICATIONS READY
        // ==================================================

        // Add when Notification model is created
        // public DbSet<Notification> Notifications { get; set; }



        // ==================================================
        // DATABASE CONFIGURATION
        // ==================================================

        protected override void OnModelCreating(
            ModelBuilder builder)
        {
            base.OnModelCreating(builder);



            // ==================================================
            // APPLICATION USER
            // ==================================================

            builder.Entity<ApplicationUser>()
                .HasIndex(x => x.Email);



            // ==================================================
            // TRADE TABLE
            // ==================================================

            builder.Entity<Trade>()
                .HasIndex(x => x.UserId);



            builder.Entity<Trade>()
                .Property(x => x.EntryPrice)
                .HasPrecision(18, 8);



            builder.Entity<Trade>()
                .Property(x => x.ExitPrice)
                .HasPrecision(18, 8);



            builder.Entity<Trade>()
                .Property(x => x.NetProfitLoss)
                .HasPrecision(18, 2);



            builder.Entity<Trade>()
                .Property(x => x.RiskAmount)
                .HasPrecision(18, 2);



            builder.Entity<Trade>()
                .Property(x => x.RiskRewardRatio)
                .HasPrecision(18, 2);



            // ==================================================
            // AI REVIEW
            // ==================================================

            builder.Entity<AIReview>()
                .HasIndex(x => x.TradeId);



            // ==================================================
            // USER SETTINGS
            // ==================================================

            builder.Entity<UserSettings>()
                .HasIndex(x => x.UserId)
                .IsUnique();



            builder.Entity<UserSettings>()
                .Property(x => x.DefaultRiskPercent)
                .HasPrecision(18, 2);



            builder.Entity<UserSettings>()
                .Property(x => x.DefaultAccountBalance)
                .HasPrecision(18, 2);



            // ==================================================
            // DATE TIME STANDARD
            // ==================================================

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                foreach (var property in entityType
                    .GetProperties()
                    .Where(p =>
                        p.ClrType == typeof(DateTime)))
                {
                    property.SetColumnType("datetime2");
                }
            }
        }
    }
}
