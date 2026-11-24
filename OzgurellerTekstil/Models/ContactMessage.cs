using System.ComponentModel.DataAnnotations;

namespace OzgurlerTekstil.Models;

public class ContactMessage
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunlu")]
    [StringLength(80)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "E-posta zorunlu")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta yazın")]
    public string Email { get; set; } = "";

    [Phone(ErrorMessage = "Geçerli bir telefon yazın")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Mesaj zorunlu")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Mesaj en az 10 karakter olmalı")]
    public string Message { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}