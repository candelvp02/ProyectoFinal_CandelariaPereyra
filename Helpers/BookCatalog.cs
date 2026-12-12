using ProyectoFinal_CandelariaPereyra.Models;

namespace ProyectoFinal_CandelariaPereyra.Helpers;

public static class BookCatalog
{
    public static readonly string[] Genres =
    {
        "Ficción", "Fantasía", "Ciencia Ficción", "Misterio", "Romance", "Terror",
        "Clásicos", "Historia", "Biografía", "Ciencia", "Tecnología", "Autoayuda",
        "Poesía", "Infantil", "Otros"
    };

    // Categoría de Google a género
    public static string MapGenre(IEnumerable<string> categories)
    {
        var text = string.Join(" ", categories).ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(text)) return "Otros";

        (string key, string genre)[] map =
        {
            ("fantasy", "Fantasía"), ("science fiction", "Ciencia Ficción"), ("mystery", "Misterio"),
            ("detective", "Misterio"), ("thriller", "Misterio"), ("romance", "Romance"),
            ("horror", "Terror"), ("classic", "Clásicos"), ("histor", "Historia"),
            ("biograph", "Biografía"), ("autobiograph", "Biografía"), ("science", "Ciencia"),
            ("comput", "Tecnología"), ("technolog", "Tecnología"), ("self-help", "Autoayuda"),
            ("poetry", "Poesía"), ("juvenile", "Infantil"), ("children", "Infantil"),
            ("fiction", "Ficción"), ("literary", "Ficción"), ("novel", "Ficción")
        };
        foreach (var (key, genre) in map)
            if (text.Contains(key)) return genre;
        return categories.First();
    }
}

public static class BookValidator
{
    // Valida el libro
    public static string? Validate(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title)) return "El título es obligatorio.";
        if (book.Title.Length > 200) return "El título no puede superar 200 caracteres.";
        if (string.IsNullOrWhiteSpace(book.Author)) return "El autor es obligatorio.";
        if (book.Author.Length > 100) return "El autor no puede superar 100 caracteres.";
        if (string.IsNullOrWhiteSpace(book.Genre)) return "Selecciona un género.";

        if (!IsValidIsbn(book.ISBN)) return "El ISBN debe tener 10 o 13 dígitos (se permiten guiones).";

        var maxYear = DateTime.Now.Year + 1;
        if (book.Year != 0 && (book.Year < 1000 || book.Year > maxYear))
            return $"El año debe estar entre 1000 y {maxYear}.";
        if (book.Pages < 0) return "Las páginas no pueden ser negativas.";
        if (book.Rating < 0 || book.Rating > 5) return "La calificación debe estar entre 1 y 5 estrellas.";
        if (book.Notes?.Length > 1000) return "Las notas no pueden superar 1000 caracteres.";
        return null;
    }

    // Valida el ISBN
    public static bool IsValidIsbn(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn)) return true;
        var clean = isbn.Replace("-", "").Replace(" ", "").ToUpperInvariant();
        return clean.Length switch
        {
            13 => clean.All(char.IsDigit),
            10 => clean[..9].All(char.IsDigit) && (char.IsDigit(clean[9]) || clean[9] == 'X'),
            _ => false
        };
    }

    public static bool TryParseInt(string? text, out int value)
    {
        if (string.IsNullOrWhiteSpace(text)) { value = 0; return true; }
        return int.TryParse(text.Trim(), out value);
    }
}
