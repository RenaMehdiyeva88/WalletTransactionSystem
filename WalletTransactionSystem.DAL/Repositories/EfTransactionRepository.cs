using WalletTransactionSystem.DAL.Entities;
using WalletTransactionSystem.DAL.Interfaces;

namespace WalletTransactionSystem.DAL.Repositories
{
    public class EfTransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context;

        public EfTransactionRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Transaction> GetAll() => _context.Transactions.ToList();

        public List<Transaction> GetByWalletId(int walletId) =>
            _context.Transactions.Where(t => t.WalletId == walletId).ToList();

        public void Add(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
        }
    }
}
