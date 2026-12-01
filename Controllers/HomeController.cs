using BankingApp.Web.Models;
using BankingApp.Web.Service;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Web.Controllers;

public class HomeController : Controller
{
    private readonly BankingDataService _bankingData;

    public HomeController(BankingDataService bankingData)
    {
        _bankingData = bankingData;
    }

    public IActionResult Index()
    {
        if (!TryGetCustomerId(out var customerId))
        {
            return RedirectToAction("Login", "Auth");
        }

        var customer = _bankingData.GetCustomer(customerId);
        if (customer is null)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return View(customer);
    }

    [HttpGet]
    public IActionResult Savings()
    {
        if (!TryGetCustomerId(out var customerId))
        {
            return RedirectToAction("Login", "Auth");
        }

        var customer = _bankingData.GetCustomer(customerId);
        if (customer is null)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return View(customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateSavings()
    {
        if (!TryGetCustomerId(out var customerId))
        {
            return RedirectToAction("Login", "Auth");
        }

        _bankingData.CreateSavingsAccount(customerId);
        TempData["Notice"] = "Your savings account is ready.";
        return RedirectToAction(nameof(Savings));
    }

    [HttpGet]
    public IActionResult Transfer()
    {
        if (!TryGetCustomerId(out var customerId))
        {
            return RedirectToAction("Login", "Auth");
        }

        var customer = _bankingData.GetCustomer(customerId);
        if (customer is null)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        return View(new TransferViewModel
        {
            Accounts = customer.Accounts
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Transfer(TransferViewModel model)
    {
        if (!TryGetCustomerId(out var customerId))
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            model.Accounts = _bankingData.GetCustomer(customerId)?.Accounts ?? [];
            return View(model);
        }

        try
        {
            _bankingData.Transfer(customerId, model.FromAccountNumber, model.ToAccountNumber, model.Amount);
            TempData["Notice"] = "Your transfer was completed.";
            return RedirectToAction(nameof(Transfer));
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            model.Accounts = _bankingData.GetCustomer(customerId)?.Accounts ?? [];
            return View(model);
        }
    }

    private bool TryGetCustomerId(out Guid customerId)
    {
        return Guid.TryParse(HttpContext.Session.GetString(AuthController.CustomerIdSessionKey), out customerId);
    }
}
