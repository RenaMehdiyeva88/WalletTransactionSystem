using WalletTransactionSystem.DAL.Enums;

namespace WalletTransactionSystem.DAL.Entities
{
    public class Transaction
    {
        public int Id { get; set; }
        public int WalletId { get; set; }
        public decimal Amount { get; set; }
        public WalletTransactionSystem.DAL.Enums.TransactionType Type { get; set; }
        public DateTime Date { get; set; }
    }
}
