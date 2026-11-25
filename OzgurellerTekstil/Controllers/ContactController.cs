using Microsoft.AspNetCore.Mvc;
using OzgurlerTekstil.Data;
using OzgurlerTekstil.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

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
    [Authorize]
    public async Task<IActionResult> Messages()
    {
        var messages = await _context.ContactMessages
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
        return View(messages);
    }
}