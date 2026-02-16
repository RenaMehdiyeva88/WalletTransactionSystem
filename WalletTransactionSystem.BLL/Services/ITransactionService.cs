using System.Collections.Generic;
using WalletTransactionSystem.DAL.Entities;
using WalletTransactionSystem.DAL.Enums;

namespace WalletTransactionSystem.BLL.Services
{
    public interface ITransactionService
    {
        void Create(int walletId, decimal amount, TransactionType type);
        List<Transaction> GetByWallet(int walletId);
        List<Transaction> GetAll();
    }
}
