using ProyectoFinal_CandelariaPereyra.Models;
using SQLite;

namespace ProyectoFinal_CandelariaPereyra.Services;

public class DatabaseService
{
    public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, "biblioteca.db3");

    private readonly SQLiteAsyncConnection database;
    private readonly Task initTask;

    public DatabaseService() : this(DatabasePath) { }

    public DatabaseService(string path)
    {
        database = new SQLiteAsyncConnection(path,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
        // Inicia la base de datos
        initTask = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        await database.CreateTableAsync<Book>();

        // Datos de prueba
        if (await database.Table<Book>().CountAsync() == 0)
            await database.InsertAllAsync(SeedData.GetSampleBooks());
    }

    // Agrega o actualiza
    public async Task<int> SaveBookAsync(Book book)
    {
        await initTask;
        if (book.Id != 0)
        {
            await database.UpdateAsync(book);
        }
        else
        {
            if (book.DateAdded == default) book.DateAdded = DateTime.Now;
            await database.InsertAsync(book);   // asigna el Id
        }
        return book.Id;
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        await initTask;
        return await database.Table<Book>().OrderByDescending(b => b.DateAdded).ToListAsync();
    }

    public async Task<Book?> GetBookAsync(int id)
    {
        await initTask;
        return await database.Table<Book>().Where(b => b.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Book?> GetBookByIsbnAsync(string isbn)
    {
        await initTask;
        if (string.IsNullOrWhiteSpace(isbn)) return null;
        return await database.Table<Book>().Where(b => b.ISBN == isbn).FirstOrDefaultAsync();
    }

    public async Task<List<Book>> GetBooksByGenreAsync(string genre)
    {
        await initTask;
        return await database.Table<Book>().Where(b => b.Genre == genre)
            .OrderByDescending(b => b.DateAdded).ToListAsync();
    }

    public async Task<List<Book>> GetReadBooksAsync()
    {
        await initTask;
        return await database.Table<Book>().Where(b => b.IsRead)
            .OrderByDescending(b => b.DateAdded).ToListAsync();
    }

    public async Task<List<Book>> GetUnreadBooksAsync()
    {
        await initTask;
        return await database.Table<Book>().Where(b => !b.IsRead)
            .OrderByDescending(b => b.DateAdded).ToListAsync();
    }

    public async Task<List<string>> GetGenresAsync()
    {
        await initTask;
        var books = await database.Table<Book>().ToListAsync();
        return books.Select(b => b.Genre).Where(g => !string.IsNullOrWhiteSpace(g))
            .Distinct().OrderBy(g => g).ToList();
    }

    public async Task<int> DeleteBookAsync(Book book)
    {
        await initTask;
        return await database.DeleteAsync(book);
    }

    public async Task<int> UpdateReadStatusAsync(int bookId, bool isRead)
    {
        await initTask;
        var book = await GetBookAsync(bookId);
        if (book is null) return 0;
        book.IsRead = isRead;
        return await database.UpdateAsync(book);
    }

    // Estadísticas
    public async Task<BookStatistics> GetStatisticsAsync()
    {
        await initTask;
        var books = await database.Table<Book>().ToListAsync();
        return new BookStatistics
        {
            Total = books.Count,
            Read = books.Count(b => b.IsRead),
            Unread = books.Count(b => !b.IsRead),
            PagesRead = books.Where(b => b.IsRead).Sum(b => b.Pages),
            BooksByGenre = books
                .GroupBy(b => string.IsNullOrWhiteSpace(b.Genre) ? "Otros" : b.Genre)
                .OrderByDescending(g => g.Count())
                .ToDictionary(g => g.Key, g => g.Count())
        };
    }
}
