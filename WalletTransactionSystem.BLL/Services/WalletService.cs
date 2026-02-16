using WalletTransactionSystem.DAL.Entities;
using WalletTransactionSystem.DAL.Enums;
using WalletTransactionSystem.DAL.Interfaces;

namespace WalletTransactionSystem.BLL.Services
{
    public class WalletService : IWalletService
    {
        private readonly IWalletRepository _walletRepo;
        private readonly ITransactionService _txService;

        public WalletService(IWalletRepository walletRepo, ITransactionService txService)
        {
            _walletRepo = walletRepo;
            _txService = txService;
        }

        public void CreateWallet(string ownerName)
        {
            if (string.IsNullOrWhiteSpace(ownerName)) throw new Exception("Owner name required");
            if (_walletRepo.GetByOwnerName(ownerName) != null) throw new Exception("Wallet already exists");

            _walletRepo.Add(new Wallet { OwnerName = ownerName, Balance = 0, IsBlocked = false, CreatedDate = DateTime.Now });
        }

        public void Deposit(int walletId, decimal amount)
        {
            var w = _walletRepo.GetById(walletId) ?? throw new Exception("Wallet not found");
            if (w.IsBlocked) throw new Exception("Wallet is blocked");
            if (amount <= 0) throw new Exception("Amount must be positive");

            w.Balance += amount;
            if (w.Balance > 10000) w.IsBlocked = true;
            _walletRepo.Update(w);

            _txService.Create(walletId, amount, TransactionType.Deposit);
        }

        public void Withdraw(int walletId, decimal amount)
        {
            var w = _walletRepo.GetById(walletId) ?? throw new Exception("Wallet not found");
            if (w.IsBlocked) throw new Exception("Wallet is blocked");
            if (amount <= 0) throw new Exception("Amount must be positive");
            if (w.Balance < amount) throw new Exception("Insufficient balance");

            w.Balance -= amount;
            _walletRepo.Update(w);

            _txService.Create(walletId, amount, TransactionType.Withdraw);
        }

        public void BlockWallet(int walletId)
        {
            var w = _walletRepo.GetById(walletId) ?? throw new Exception("Wallet not found");
            w.IsBlocked = true;
            _walletRepo.Update(w);
        }

        public List<Wallet> GetAllWallets() => _walletRepo.GetAll();
    }
}