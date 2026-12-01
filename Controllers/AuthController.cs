using BankingApp.Web.Models;
using BankingApp.Web.Service;
using Microsoft.AspNetCore.Mvc;

namespace BankingApp.Web.Controllers;

public class AuthController : Controller
{
    public const string CustomerIdSessionKey = "CustomerId";
    private readonly BankingDataService _bankingData;

    public AuthController(BankingDataService bankingData)
    {
        _bankingData = bankingData;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetString(CustomerIdSessionKey) is not null)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var customer = _bankingData.Authenticate(model.Email, model.Password);
        if (customer is null)
        {
            ModelState.AddModelError(string.Empty, "Email or password is incorrect.");
            return View(model);
        }

        HttpContext.Session.SetString(CustomerIdSessionKey, customer.Id.ToString());
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var customer = _bankingData.Register(model.Name, model.Email, model.Password);
            HttpContext.Session.SetString(CustomerIdSessionKey, customer.Id.ToString());
            return RedirectToAction("Index", "Home");
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(nameof(model.Email), exception.Message);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}
