using WalletTransactionSystem.DAL.Entities;
using WalletTransactionSystem.DAL.Enums;
using WalletTransactionSystem.DAL.Interfaces;

namespace WalletTransactionSystem.BLL.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repository;

        public TransactionService(ITransactionRepository repository)
        {
            _repository = repository;
        }

        public void Create(int walletId, decimal amount, TransactionType type)
        {
            if (walletId <= 0) throw new Exception("Invalid wallet id");
            if (amount <= 0) throw new Exception("Amount must be greater than zero");

            var transaction = new Transaction
            {
                WalletId = walletId,
                Amount = amount,
                Type = type,
                Date = DateTime.Now
            };

            _repository.Add(transaction);
        }

        public List<Transaction> GetByWallet(int walletId)
        {
            if (walletId <= 0) throw new Exception("Invalid wallet id");
            return _repository.GetByWalletId(walletId);
        }

        public List<Transaction> GetAll() => _repository.GetAll();
    }
}
