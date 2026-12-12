using ProyectoFinal_CandelariaPereyra.Models;

namespace ProyectoFinal_CandelariaPereyra.Services;

// Libros de prueba
public static class SeedData
{
    private static string Cover(string isbn) => $"https://covers.openlibrary.org/b/isbn/{isbn}-M.jpg";

    public static List<Book> GetSampleBooks()
    {
        var now = DateTime.Now;
        return new List<Book>
        {
            new() { Title = "Cien años de soledad", Author = "Gabriel García Márquez", ISBN = "9780307474728", Year = 1967, Genre = "Ficción", Pages = 471, CoverUrl = Cover("9780307474728"), IsRead = true, Rating = 5, Notes = "Obra maestra del realismo mágico.", DateAdded = now.AddDays(-60) },
            new() { Title = "Don Quijote de la Mancha", Author = "Miguel de Cervantes", ISBN = "9788420412146", Year = 1605, Genre = "Clásicos", Pages = 1056, CoverUrl = Cover("9788420412146"), IsRead = false, Rating = 0, Notes = "Pendiente: leer por capítulos.", DateAdded = now.AddDays(-55) },
            new() { Title = "1984", Author = "George Orwell", ISBN = "9780451524935", Year = 1949, Genre = "Ciencia Ficción", Pages = 328, CoverUrl = Cover("9780451524935"), IsRead = true, Rating = 5, Notes = "Distopía imprescindible.", DateAdded = now.AddDays(-50) },
            new() { Title = "El Hobbit", Author = "J.R.R. Tolkien", ISBN = "9780547928227", Year = 1937, Genre = "Fantasía", Pages = 300, CoverUrl = Cover("9780547928227"), IsRead = true, Rating = 4, Notes = "", DateAdded = now.AddDays(-45) },
            new() { Title = "Harry Potter y la piedra filosofal", Author = "J.K. Rowling", ISBN = "9780747532699", Year = 1997, Genre = "Fantasía", Pages = 223, CoverUrl = Cover("9780747532699"), IsRead = true, Rating = 5, Notes = "Para releer.", DateAdded = now.AddDays(-40) },
            new() { Title = "Sapiens: De animales a dioses", Author = "Yuval Noah Harari", ISBN = "9780062316110", Year = 2011, Genre = "Historia", Pages = 443, CoverUrl = Cover("9780062316110"), IsRead = false, Rating = 0, Notes = "", DateAdded = now.AddDays(-35) },
            new() { Title = "Asesinato en el Orient Express", Author = "Agatha Christie", ISBN = "9780062693662", Year = 1934, Genre = "Misterio", Pages = 256, CoverUrl = Cover("9780062693662"), IsRead = true, Rating = 4, Notes = "Final sorprendente.", DateAdded = now.AddDays(-30) },
            new() { Title = "Orgullo y prejuicio", Author = "Jane Austen", ISBN = "9780141439518", Year = 1813, Genre = "Romance", Pages = 279, CoverUrl = Cover("9780141439518"), IsRead = false, Rating = 0, Notes = "", DateAdded = now.AddDays(-25) },
            new() { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", Year = 2008, Genre = "Tecnología", Pages = 464, CoverUrl = Cover("9780132350884"), IsRead = true, Rating = 4, Notes = "Útil para el curso de MAUI.", DateAdded = now.AddDays(-20) },
            new() { Title = "Breve historia del tiempo", Author = "Stephen Hawking", ISBN = "9780553380163", Year = 1988, Genre = "Ciencia", Pages = 212, CoverUrl = Cover("9780553380163"), IsRead = false, Rating = 0, Notes = "", DateAdded = now.AddDays(-15) },
            new() { Title = "Drácula", Author = "Bram Stoker", ISBN = "9780141439846", Year = 1897, Genre = "Terror", Pages = 418, CoverUrl = Cover("9780141439846"), IsRead = true, Rating = 3, Notes = "", DateAdded = now.AddDays(-10) },
            new() { Title = "El poder del ahora", Author = "Eckhart Tolle", ISBN = "9781577314806", Year = 1997, Genre = "Autoayuda", Pages = 229, CoverUrl = Cover("9781577314806"), IsRead = false, Rating = 0, Notes = "", DateAdded = now.AddDays(-5) },
            new() { Title = "Dune", Author = "Frank Herbert", ISBN = "9780441172719", Year = 1965, Genre = "Ciencia Ficción", Pages = 688, CoverUrl = Cover("9780441172719"), IsRead = true, Rating = 5, Notes = "Mi favorita de ciencia ficción.", DateAdded = now.AddDays(-2) },
        };
    }
}
