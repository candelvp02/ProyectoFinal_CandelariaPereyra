namespace ProyectoFinal_CandelariaPereyra.Models;

public class BookDetail
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public int PageCount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string CoverUrl { get; set; } = string.Empty;
    public List<string> Categories { get; set; } = new();

    public string CategoriesText => Categories.Count == 0 ? "Sin categoría" : string.Join(", ", Categories);
}
