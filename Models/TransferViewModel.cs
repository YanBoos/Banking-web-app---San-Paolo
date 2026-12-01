using System.ComponentModel.DataAnnotations;

namespace BankingApp.Web.Models;

public class TransferViewModel
{
    [Required]
    public string FromAccountNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(32)]
    public string ToAccountNumber { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "1000000000")]
    public decimal Amount { get; set; }

    public List<Account> Accounts { get; set; } = [];
}
