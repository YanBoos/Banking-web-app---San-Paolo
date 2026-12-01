using System.Security.Cryptography;
using System.Text.Json;
using BankingApp.Web.Models;

namespace BankingApp.Web.Service;

public class BankingDataService
{
    private const int PasswordIterations = 210_000;
    private readonly object _lock = new();
    private readonly string _dataFilePath;
    private readonly List<Customer> _customers;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public BankingDataService(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDirectory);
        _dataFilePath = Path.Combine(dataDirectory, "banking-data.json");
        _customers = File.Exists(_dataFilePath)
            ? JsonSerializer.Deserialize<List<Customer>>(File.ReadAllText(_dataFilePath))
                ?? throw new InvalidDataException("The banking data file is empty or invalid.")
            : [];
    }

    public Customer Register(string name, string email, string password)
    {
        lock (_lock)
        {
            var normalizedEmail = email.Trim();
            if (_customers.Any(customer => string.Equals(customer.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("An account with this email already exists.");
            }

            var customerId = Guid.NewGuid();
            var customer = new Customer
            {
                Id = customerId,
                Name = name.Trim(),
                Email = normalizedEmail,
                PasswordHash = HashPassword(password),
                Accounts =
                [
                    new Account
                    {
                        AccountNumber = CreateAccountNumber(),
                        AccountType = "Checking",
                        CustomerId = customerId
                    }
                ]
            };
            _customers.Add(customer);
            try
            {
                Save();
            }
            catch
            {
                _customers.Remove(customer);
                throw;
            }

            return customer;
        }
    }

    public Customer? Authenticate(string email, string password)
    {
        lock (_lock)
        {
            var customer = _customers.FirstOrDefault(candidate =>
                string.Equals(candidate.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));
            return customer is not null && VerifyPassword(password, customer.PasswordHash)
                ? customer
                : null;
        }
    }

    public Customer? GetCustomer(Guid customerId)
    {
        lock (_lock)
        {
            return _customers.FirstOrDefault(customer => customer.Id == customerId);
        }
    }

    public void CreateSavingsAccount(Guid customerId)
    {
        lock (_lock)
        {
            var customer = _customers.FirstOrDefault(candidate => candidate.Id == customerId)
                ?? throw new InvalidOperationException("The customer account could not be found.");
            var account = new Account
            {
                AccountNumber = CreateAccountNumber(),
                AccountType = "Savings",
                CustomerId = customer.Id
            };
            customer.Accounts.Add(account);
            try
            {
                Save();
            }
            catch
            {
                customer.Accounts.Remove(account);
                throw;
            }
        }
    }

    public void Transfer(Guid customerId, string fromAccountNumber, string toAccountNumber, decimal amount)
    {
        if (amount <= 0)
        {
            throw new InvalidOperationException("Enter an amount greater than zero.");
        }

        lock (_lock)
        {
            var customer = _customers.FirstOrDefault(candidate => candidate.Id == customerId)
                ?? throw new InvalidOperationException("The customer account could not be found.");
            var source = customer.Accounts.FirstOrDefault(account => account.AccountNumber == fromAccountNumber)
                ?? throw new InvalidOperationException("Choose one of your accounts to transfer from.");
            var destination = _customers
                .SelectMany(candidate => candidate.Accounts)
                .FirstOrDefault(account => account.AccountNumber == toAccountNumber);

            if (destination is null)
            {
                throw new InvalidOperationException("The destination account could not be found.");
            }

            if (source.AccountNumber == destination.AccountNumber)
            {
                throw new InvalidOperationException("Choose a different destination account.");
            }

            if (source.Balance < amount)
            {
                throw new InvalidOperationException("There are not enough funds in the selected account.");
            }

            source.Balance -= amount;
            destination.Balance += amount;
            try
            {
                Save();
            }
            catch
            {
                source.Balance += amount;
                destination.Balance -= amount;
                throw;
            }
        }
    }

    private void Save()
    {
        var temporaryPath = $"{_dataFilePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(_customers, JsonOptions));
            File.Move(temporaryPath, _dataFilePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private string CreateAccountNumber()
    {
        string accountNumber;
        do
        {
            accountNumber = RandomNumberGenerator.GetInt32(100_000_000, 1_000_000_000).ToString();
        } while (_customers.SelectMany(customer => customer.Accounts)
            .Any(account => account.AccountNumber == accountNumber));

        return accountNumber;
    }

    private static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, PasswordIterations, HashAlgorithmName.SHA256, 32);
        return $"{PasswordIterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string passwordHash)
    {
        var parts = passwordHash.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out var iterations) || iterations < 1)
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(parts[1]);
            var expectedHash = Convert.FromBase64String(parts[2]);
            var actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
