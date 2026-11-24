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

    public string? ImageUrl { get; set; }
    public string? TrendyolUrl { get; set; }
    public string? InstagramUrl { get; set; }
}