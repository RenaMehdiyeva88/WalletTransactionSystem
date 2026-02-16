using System.Globalization;
using WalletTransactionSystem.DAL.Entities;
using WalletTransactionSystem.DAL.Interfaces;

namespace WalletTransactionSystem.DAL.Repositories
{
    public class WalletRepository : IWalletRepository
    {
        private readonly string _filePath;
        public WalletRepository(string directory)
        {
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
            _filePath = Path.Combine(directory, "wallets.txt");
            if (!File.Exists(_filePath)) File.Create(_filePath).Close();
        }

        public List<Wallet> GetAll()
        {
            var list = new List<Wallet>();
            foreach (var line in File.ReadAllLines(_filePath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split('|');
                list.Add(new Wallet
                {
                    Id = int.Parse(p[0]),
                    OwnerName = p[1],
                    Balance = decimal.Parse(p[2], CultureInfo.InvariantCulture),
                    IsBlocked = bool.Parse(p[3]),
                    CreatedDate = DateTime.Parse(p[4], CultureInfo.InvariantCulture)
                });
            }
            return list;
        }

        public Wallet GetById(int id) => GetAll().FirstOrDefault(w => w.Id == id);
        public Wallet GetByOwnerName(string ownerName) => GetAll().FirstOrDefault(w => w.OwnerName.Equals(ownerName, StringComparison.OrdinalIgnoreCase));

        public void Add(Wallet wallet)
        {
            var wallets = GetAll();
            wallet.Id = wallets.Any() ? wallets.Max(w => w.Id) + 1 : 1;
            wallets.Add(wallet);
            WriteAll(wallets);
        }

        public void Update(Wallet wallet)
        {
            var wallets = GetAll();
            var existing = wallets.FirstOrDefault(w => w.Id == wallet.Id);
            if (existing == null) throw new Exception("Wallet not found");
            existing.OwnerName = wallet.OwnerName;
            existing.Balance = wallet.Balance;
            existing.IsBlocked = wallet.IsBlocked;
            existing.CreatedDate = wallet.CreatedDate;
            WriteAll(wallets);
        }

        private void WriteAll(List<Wallet> wallets)
        {
            var lines = wallets.Select(w => $"{w.Id}|{w.OwnerName}|{w.Balance.ToString(CultureInfo.InvariantCulture)}|{w.IsBlocked}|{w.CreatedDate.ToString(CultureInfo.InvariantCulture)}");
            File.WriteAllLines(_filePath, lines);
        }
    }
}