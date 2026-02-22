using Microsoft.EntityFrameworkCore;
using LedgerAPI.Models.DTO;

namespace LedgerAPI.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> dbContextOptions) : base(dbContextOptions){ }

        public DbSet<EntityDTO> Entity { get; set; } = null!;
        public DbSet<CurrencyDTO> Currency { get; set; } = null!;
        public DbSet<AccountTypeDTO> AccountType { get; set; } = null!;
        public DbSet<AccountDTO> Account { get; set; } = null!;
        public DbSet<EntryDTO> Entry { get; set; } = null!;
        public DbSet<TransactionDTO> Transaction { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EntityDTO>()
                .Property(p => p.DateCreated)
                .HasDefaultValueSql("NOW()");

            modelBuilder.Entity<AccountDTO>()
                .Property(p => p.DateCreated)
                .HasDefaultValueSql("NOW()");

            modelBuilder.Entity<AccountDTO>()
                .Property(p => p.DateUpdated)
                .HasDefaultValueSql("NOW()");

            modelBuilder.Entity<TransactionDTO>()
                .Property(p => p.DateCreated)
                .HasDefaultValueSql("NOW()");

            modelBuilder.Entity<EntryDTO>()
                .Property(p => p.DateCreated)
                .HasDefaultValueSql("NOW()");

            base.OnModelCreating(modelBuilder);
        }
    }

}
