namespace ProyectoFinal_CandelariaPereyra.Models;

// Datos de estadísticas
public class BookStatistics
{
    public int Total { get; set; }
    public int Read { get; set; }
    public int Unread { get; set; }
    public int PagesRead { get; set; }
    public Dictionary<string, int> BooksByGenre { get; set; } = new();

    public double ReadPercentage => Total == 0 ? 0 : Math.Round(Read * 100.0 / Total, 1);
}
