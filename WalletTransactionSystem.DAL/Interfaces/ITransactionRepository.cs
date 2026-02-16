using System.Collections.Generic;
using WalletTransactionSystem.DAL.Entities;

namespace WalletTransactionSystem.DAL.Interfaces
{
    public interface ITransactionRepository
    {
        List<Transaction> GetAll();
        List<Transaction> GetByWalletId(int walletId);
        void Add(Transaction transaction);
    }
}
