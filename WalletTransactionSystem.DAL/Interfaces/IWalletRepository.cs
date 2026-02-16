using System.Collections.Generic;
using WalletTransactionSystem.DAL.Entities;

namespace WalletTransactionSystem.DAL.Interfaces
{
    public interface IWalletRepository
    {
        List<Wallet> GetAll();
        Wallet GetById(int id);
        Wallet GetByOwnerName(string ownerName);
        void Add(Wallet wallet);
        void Update(Wallet wallet);
    }
}
