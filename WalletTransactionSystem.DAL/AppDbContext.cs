using Microsoft.EntityFrameworkCore;
using WalletTransactionSystem.DAL.Entities;

namespace WalletTransactionSystem.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}
