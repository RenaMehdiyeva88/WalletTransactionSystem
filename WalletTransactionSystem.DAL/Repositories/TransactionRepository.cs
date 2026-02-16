using System.Globalization;
using WalletTransactionSystem.DAL.Entities;
using WalletTransactionSystem.DAL.Enums;
using WalletTransactionSystem.DAL.Interfaces;

namespace WalletTransactionSystem.DAL.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly string _filePath;
        public TransactionRepository(string directory)
        {
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
            _filePath = Path.Combine(directory, "transactions.txt");
            if (!File.Exists(_filePath)) File.Create(_filePath).Close();
        }

        public List<Transaction> GetAll()
        {
            var list = new List<Transaction>();
            foreach (var line in File.ReadAllLines(_filePath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split('|');
                list.Add(new Transaction
                {
                    Id = int.Parse(p[0]),
                    WalletId = int.Parse(p[1]),
                    Amount = decimal.Parse(p[2], CultureInfo.InvariantCulture),
                    Type = Enum.Parse<TransactionType>(p[3]),
                    Date = DateTime.Parse(p[4], CultureInfo.InvariantCulture)
                });
            }
            return list;
        }

        public List<Transaction> GetByWalletId(int walletId) => GetAll().Where(t => t.WalletId == walletId).ToList();

        public void Add(Transaction transaction)
        {
            var list = GetAll();
            transaction.Id = list.Any() ? list.Max(t => t.Id) + 1 : 1;
            list.Add(transaction);
            WriteAll(list);
        }

        private void WriteAll(List<Transaction> list)
        {
            var lines = list.Select(t => $"{t.Id}|{t.WalletId}|{t.Amount.ToString(CultureInfo.InvariantCulture)}|{t.Type}|{t.Date.ToString(CultureInfo.InvariantCulture)}");
            File.WriteAllLines(_filePath, lines);
        }
    }
}