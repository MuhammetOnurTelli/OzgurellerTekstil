using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace OzgurellerTekstil.Controllers;

public class AccountController : Controller
{
    private readonly IConfiguration _config;

    public AccountController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string password, string? returnUrl)
    {
        var adminPassword = _config["Admin:Password"];

        if (string.IsNullOrEmpty(adminPassword) || !PasswordsMatch(password, adminPassword))
        {
            ViewBag.Error = "Parola yanlış.";
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        var claims = new List<Claim> { new Claim(ClaimTypes.Name, "Yönetici") };
        var identity = new ClaimsIdentity(claims, "Cookies");
        await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        return RedirectToAction("Index", "Categories");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("Cookies");
        return RedirectToAction("Index", "Home");
    }

    // İki parolanın SHA-256 özetini alıp sabit sürede karşılaştırır.
    private static bool PasswordsMatch(string? entered, string expected)
    {
        var a = SHA256.HashData(Encoding.UTF8.GetBytes(entered ?? ""));
        var b = SHA256.HashData(Encoding.UTF8.GetBytes(expected));
        return CryptographicOperations.FixedTimeEquals(a, b);
    }
}