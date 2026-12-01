namespace BankingApp.Web.Models
{
    public class Account
    {
        public string AccountNumber { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public string AccountType { get; set; } = string.Empty;
        public Guid CustomerId { get; set; }
    }
}