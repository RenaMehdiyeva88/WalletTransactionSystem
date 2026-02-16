using System.Collections.Generic;
using WalletTransactionSystem.DAL.Entities;

namespace WalletTransactionSystem.BLL.Services
{
    public interface IWalletService
    {
        void CreateWallet(string ownerName);
        void Deposit(int walletId, decimal amount);
        void Withdraw(int walletId, decimal amount);
        void BlockWallet(int walletId);
        List<Wallet> GetAllWallets();
    }
}
