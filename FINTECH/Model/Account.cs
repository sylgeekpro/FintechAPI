namespace FINTECH.Model
{
    public class Account
    {
        public readonly string AccountNumber ;

        public int Id { get; set; }
        public int UserId { get; set; }
        public string Currency { get; set; } = "USD";
        public decimal Balance { get; set; } = 0;
        public User User { get; set; }
    }
}
