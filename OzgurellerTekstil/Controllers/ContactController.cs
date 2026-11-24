using Microsoft.AspNetCore.Mvc;
using OzgurlerTekstil.Data;
using OzgurlerTekstil.Models;

namespace OzgurlerTekstil.Controllers;

public class ContactController : Controller
{
    private readonly AppDbContext _context;

    public ContactController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index([Bind("FullName,Email,Phone,Message")] ContactMessage model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _context.ContactMessages.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Mesajınız alındı, teşekkür ederiz.";
        return RedirectToAction(nameof(Index));
    }
}