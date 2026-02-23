
using WalletTransactionSystem.DAL.Entities;
using WalletTransactionSystem.DAL.Interfaces;

namespace WalletTransactionSystem.DAL.Repositories
{
    public class EfWalletRepository : IWalletRepository
    {
        private readonly AppDbContext _context;

        public EfWalletRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Wallet> GetAll() => _context.Wallets.ToList();

        public Wallet GetById(int id) => _context.Wallets.Find(id);

        public Wallet GetByOwnerName(string ownerName) =>
            _context.Wallets.FirstOrDefault(w => w.OwnerName == ownerName);

        public void Add(Wallet wallet)
        {
            _context.Wallets.Add(wallet);
            _context.SaveChanges();
        }

        public void Update(Wallet wallet)
        {
            _context.Wallets.Update(wallet);
            _context.SaveChanges();
        }
    }
}
