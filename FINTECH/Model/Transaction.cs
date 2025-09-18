namespace FINTECH.Model
{
    public class Transaction
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } // Deposit, Withdraw, Transfer
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public Account Account { get; set; }
    }
}
