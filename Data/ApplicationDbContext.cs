using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TradinProJournal.Core.Entities;

namespace TradinProJournal.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Trade> Trades => Set<Trade>();
        public DbSet<Strategy> Strategies => Set<Strategy>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<TradeTag> TradeTags => Set<TradeTag>();
        public DbSet<ErrorLog> ErrorLogs => Set<ErrorLog>();

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Trade relationships and constraints
            builder.Entity<Trade>()
                .Property(t => t.Quantity)
                .HasPrecision(18, 6);

            builder.Entity<Trade>()
                .Property(t => t.EntryPrice)
                .HasPrecision(18, 6);

            builder.Entity<Trade>()
                .Property(t => t.ExitPrice)
                .HasPrecision(18, 6);

            builder.Entity<Trade>()
                .Property(t => t.Commission)
                .HasPrecision(18, 2);

            builder.Entity<Trade>()
                .Property(t => t.NetPnL)
                .HasPrecision(18, 2);

            builder.Entity<Trade>()
                .HasOne(t => t.User)
                .WithMany(u => u.Trades)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Trade>()
                .HasOne(t => t.Strategy)
                .WithMany(s => s.Trades)
                .HasForeignKey(t => t.StrategyId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure Strategy relationships
            builder.Entity<Strategy>()
                .HasOne(s => s.User)
                .WithMany(u => u.Strategies)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Tag relationships
            builder.Entity<Tag>()
                .HasOne(t => t.User)
                .WithMany(u => u.Tags)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure TradeTag Many-to-Many composite key
            builder.Entity<TradeTag>()
                .HasKey(tt => new { tt.TradeId, tt.TagId });

            builder.Entity<TradeTag>()
                .HasOne(tt => tt.Trade)
                .WithMany(t => t.TradeTags)
                .HasForeignKey(tt => tt.TradeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<TradeTag>()
                .HasOne(tt => tt.Tag)
                .WithMany(tag => tag.TradeTags)
                .HasForeignKey(tt => tt.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}