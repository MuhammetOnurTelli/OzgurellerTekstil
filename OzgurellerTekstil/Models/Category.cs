using System.ComponentModel.DataAnnotations;

namespace OzgurlerTekstil.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunlu")]
    [StringLength(60)]
    public string Name { get; set; } = "";

    [StringLength(300)]
    public string? Description { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres yazın")]
    [RegularExpression(@"^https?://.+", ErrorMessage = "Adres http:// veya https:// ile başlamalı")]
    public string? ImageUrl { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres yazın")]
    [RegularExpression(@"^https?://.+", ErrorMessage = "Adres http:// veya https:// ile başlamalı")]
    public string? TrendyolUrl { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres yazın")]
    [RegularExpression(@"^https?://.+", ErrorMessage = "Adres http:// veya https:// ile başlamalı")]
    public string? InstagramUrl { get; set; }
}