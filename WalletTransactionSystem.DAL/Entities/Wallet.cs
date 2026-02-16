namespace WalletTransactionSystem.DAL.Entities
{
    public class Wallet
    {
        public int Id { get; set; }
        public string OwnerName { get; set; }
        public decimal Balance { get; set; }
        public bool IsBlocked { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
