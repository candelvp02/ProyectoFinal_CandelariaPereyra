using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using ProyectoFinal_CandelariaPereyra.Models;

namespace ProyectoFinal_CandelariaPereyra.Services;

public class BookApiService
{
    private readonly HttpClient httpClient;
    private const string API_URL = "https://www.googleapis.com/books/v1/volumes";

    // API key opcional de Google Books
    private static readonly string? ApiKey = Environment.GetEnvironmentVariable("GOOGLE_BOOKS_API_KEY");

    public BookApiService()
    {
        httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    // Busca libros
    public async Task<List<BookSearchResult>> SearchBooksAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return new();

        var q = query.Trim();
        var digits = q.Replace("-", "").Replace(" ", "");
        if ((digits.Length is 10 or 13) && digits.All(c => char.IsDigit(c) || c == 'X'))
            q = "isbn:" + digits;                       // por ISBN

        var url = $"{API_URL}?q={Uri.EscapeDataString(q)}&maxResults=20&printType=books";
        using var json = await GetJsonAsync(url);

        var results = new List<BookSearchResult>();
        if (!json.RootElement.TryGetProperty("items", out var items)) return results;

        foreach (var item in items.EnumerateArray())
        {
            var info = item.TryGetProperty("volumeInfo", out var v) ? v : default;
            if (info.ValueKind != JsonValueKind.Object) continue;

            results.Add(new BookSearchResult
            {
                Id = GetString(item, "id"),
                Title = GetString(info, "title", "Sin título"),
                Author = JoinArray(info, "authors", "Autor desconocido"),
                ThumbnailUrl = GetThumbnail(info)
            });
        }
        return results;
    }

    // Detalle de un libro
    public async Task<BookDetail> GetBookDetailAsync(string bookId)
    {
        using var json = await GetJsonAsync($"{API_URL}/{Uri.EscapeDataString(bookId)}");
        var info = json.RootElement.GetProperty("volumeInfo");

        var detail = new BookDetail
        {
            Title = GetString(info, "title", "Sin título"),
            Author = JoinArray(info, "authors", "Autor desconocido"),
            PublishedYear = ParseYear(GetString(info, "publishedDate")),
            PageCount = info.TryGetProperty("pageCount", out var pc) && pc.ValueKind == JsonValueKind.Number ? pc.GetInt32() : 0,
            Description = StripHtml(GetString(info, "description", "Sin descripción disponible.")),
            CoverUrl = GetThumbnail(info),
            ISBN = GetIsbn(info)
        };
        if (info.TryGetProperty("categories", out var cats) && cats.ValueKind == JsonValueKind.Array)
            detail.Categories = cats.EnumerateArray().Select(c => c.GetString() ?? "").Where(c => c != "").ToList();
        return detail;
    }

    // Métodos de apoyo
    private async Task<JsonDocument> GetJsonAsync(string url)
    {
        if (!string.IsNullOrWhiteSpace(ApiKey))
            url += (url.Contains('?') ? "&" : "?") + "key=" + Uri.EscapeDataString(ApiKey);

        using var response = await httpClient.GetAsync(url);
        if (response.StatusCode == HttpStatusCode.TooManyRequests)
            throw new ApiLimitException("Google Books alcanzó su límite de consultas (cuota diaria sin API key). " +
                "Inténtalo más tarde o configura una API key gratuita (ver README).");
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"La API respondió con un error ({(int)response.StatusCode}).");

        var stream = await response.Content.ReadAsStreamAsync();
        return await JsonDocument.ParseAsync(stream);
    }

    private static string GetString(JsonElement el, string name, string fallback = "") =>
        el.ValueKind == JsonValueKind.Object && el.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.String
            ? p.GetString() ?? fallback : fallback;

    private static string JoinArray(JsonElement el, string name, string fallback)
    {
        if (el.TryGetProperty(name, out var arr) && arr.ValueKind == JsonValueKind.Array)
        {
            var items = arr.EnumerateArray().Select(a => a.GetString()).Where(s => !string.IsNullOrWhiteSpace(s));
            var text = string.Join(", ", items);
            if (text != "") return text;
        }
        return fallback;
    }

    private static string GetThumbnail(JsonElement info)
    {
        if (info.TryGetProperty("imageLinks", out var links))
        {
            var url = GetString(links, "thumbnail");
            if (url == "") url = GetString(links, "smallThumbnail");
            return url.Replace("http://", "https://");
        }
        return "";
    }

    private static string GetIsbn(JsonElement info)
    {
        if (!info.TryGetProperty("industryIdentifiers", out var ids) || ids.ValueKind != JsonValueKind.Array) return "";
        string isbn10 = "", isbn13 = "";
        foreach (var id in ids.EnumerateArray())
        {
            var type = GetString(id, "type");
            if (type == "ISBN_13") isbn13 = GetString(id, "identifier");
            else if (type == "ISBN_10") isbn10 = GetString(id, "identifier");
        }
        return isbn13 != "" ? isbn13 : isbn10;
    }

    private static int ParseYear(string date) =>
        date.Length >= 4 && int.TryParse(date[..4], out var y) ? y : 0;

    private static string StripHtml(string html) =>
        WebUtility.HtmlDecode(Regex.Replace(html, "<.*?>", " ")).Replace("  ", " ").Trim();
}

// Límite de consultas agotado
public class ApiLimitException : HttpRequestException
{
    public ApiLimitException(string message) : base(message) { }
}
