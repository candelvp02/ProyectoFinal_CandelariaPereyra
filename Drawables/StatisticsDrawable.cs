using System.Globalization;
using Microsoft.Maui.Graphics;

namespace ProyectoFinal_CandelariaPereyra.Drawables;

// Dibuja las estadísticas
public class StatisticsDrawable : IDrawable
{
    public int TotalBooks { get; set; }
    public int ReadBooks { get; set; }
    public int UnreadBooks { get; set; }
    public int PagesRead { get; set; }
    public Dictionary<string, int> BooksByGenre { get; set; } = new();
    public bool IsDarkTheme { get; set; }

    // Alto de cada sección
    public const float NumbersHeight = 130;
    public const float PieHeight = 300;
    public const float BarTitleHeight = 50;
    public const float BarRowHeight = 38;

    public static float RequiredHeight(int genreCount) =>
        NumbersHeight + PieHeight + BarTitleHeight + Math.Max(genreCount, 1) * BarRowHeight + 20;

    // Colores
    private Color Primary => IsDarkTheme ? Color.FromArgb("#CD853F") : Color.FromArgb("#8B4513");
    private Color Secondary => IsDarkTheme ? Color.FromArgb("#DEB887") : Color.FromArgb("#D2691E");
    private Color Surface => IsDarkTheme ? Color.FromArgb("#3D3020") : Color.FromArgb("#FFF8DC");
    private Color TextColor => IsDarkTheme ? Color.FromArgb("#F5E9D5") : Color.FromArgb("#3B2A1A");
    private Color MutedText => IsDarkTheme ? Color.FromArgb("#B8A58A") : Color.FromArgb("#7A6650");
    private Color Track => IsDarkTheme ? Color.FromArgb("#55452F") : Color.FromArgb("#E8D8C0");
    private Color ReadColor => IsDarkTheme ? Color.FromArgb("#8FBF6A") : Color.FromArgb("#5B8C3A");

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.SaveState();
        DrawStatNumbers(canvas, new RectF(dirtyRect.X, dirtyRect.Y, dirtyRect.Width, NumbersHeight));
        DrawPieChart(canvas, new RectF(dirtyRect.X, dirtyRect.Y + NumbersHeight, dirtyRect.Width, PieHeight));
        float barsTop = dirtyRect.Y + NumbersHeight + PieHeight;
        DrawBarChart(canvas, new RectF(dirtyRect.X, barsTop, dirtyRect.Width, dirtyRect.Height - (barsTop - dirtyRect.Y)));
        canvas.RestoreState();
    }

    // Números grandes
    private void DrawStatNumbers(ICanvas canvas, RectF area)
    {
        var items = new (string value, string label, Color color)[]
        {
            (TotalBooks.ToString(), "Total libros", Primary),
            (ReadBooks.ToString(), "Leídos", ReadColor),
            (PagesRead.ToString("N0", CultureInfo.CurrentCulture), "Págs. leídas", Secondary)
        };

        area = new RectF(area.X + 2, area.Y + 4, area.Width - 4, area.Height);   // margen
        float gap = 10;
        float cardW = (area.Width - gap * (items.Length - 1)) / items.Length;
        float cardH = area.Height - 16;

        for (int i = 0; i < items.Length; i++)
        {
            float x = area.X + i * (cardW + gap);
            canvas.FillColor = Surface;
            canvas.FillRoundedRectangle(x, area.Y, cardW, cardH, 14);
            canvas.StrokeColor = items[i].color;
            canvas.StrokeSize = 2;
            canvas.DrawRoundedRectangle(x, area.Y, cardW, cardH, 14);

            canvas.FontColor = items[i].color;
            canvas.FontSize = items[i].value.Length > 5 ? 28 : 40;
            canvas.DrawString(items[i].value, x, area.Y + 18, cardW, 56,
                HorizontalAlignment.Center, VerticalAlignment.Center);

            canvas.FontColor = MutedText;
            canvas.FontSize = 13;
            canvas.DrawString(items[i].label, x, area.Y + 76, cardW, 28,
                HorizontalAlignment.Center, VerticalAlignment.Center);
        }
    }

    // Gráfico de dona
    private void DrawPieChart(ICanvas canvas, RectF area)
    {
        canvas.FontColor = TextColor;
        canvas.FontSize = 18;
        canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
        canvas.DrawString("Leídos vs Pendientes", area.X, area.Y, area.Width, 30,
            HorizontalAlignment.Left, VerticalAlignment.Center);
        canvas.Font = Microsoft.Maui.Graphics.Font.Default;

        float size = Math.Min(area.Width * 0.5f, area.Height - 50);
        float cx = area.X + size / 2 + 10;
        float cy = area.Y + 40 + size / 2;
        float outer = size / 2;
        float inner = outer * 0.58f;

        if (TotalBooks == 0)
        {
            FillRingSector(canvas, cx, cy, inner, outer, 0, 360, Track);
        }
        else
        {
            float readSweep = 360f * ReadBooks / TotalBooks;
            if (ReadBooks > 0) FillRingSector(canvas, cx, cy, inner, outer, -90, -90 + readSweep, ReadColor);
            if (UnreadBooks > 0) FillRingSector(canvas, cx, cy, inner, outer, -90 + readSweep, 270, Secondary);
        }

        // Porcentaje
        double pct = TotalBooks == 0 ? 0 : ReadBooks * 100.0 / TotalBooks;
        canvas.FontColor = TextColor;
        canvas.FontSize = 26;
        canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
        canvas.DrawString($"{pct:0}%", cx - inner, cy - 20, inner * 2, 30, HorizontalAlignment.Center, VerticalAlignment.Center);
        canvas.Font = Microsoft.Maui.Graphics.Font.Default;
        canvas.FontColor = MutedText;
        canvas.FontSize = 12;
        canvas.DrawString("leído", cx - inner, cy + 8, inner * 2, 20, HorizontalAlignment.Center, VerticalAlignment.Center);

        // Leyenda
        float lx = cx + outer + 28;
        DrawLegend(canvas, lx, cy - 30, ReadColor, $"Leídos: {ReadBooks}", area.Right - lx);
        DrawLegend(canvas, lx, cy + 6, Secondary, $"Pendientes: {UnreadBooks}", area.Right - lx);
    }

    private void DrawLegend(ICanvas canvas, float x, float y, Color color, string text, float width)
    {
        canvas.FillColor = color;
        canvas.FillRoundedRectangle(x, y + 6, 16, 16, 4);
        canvas.FontColor = TextColor;
        canvas.FontSize = 15;
        canvas.DrawString(text, x + 24, y, Math.Max(width - 24, 60), 28, HorizontalAlignment.Left, VerticalAlignment.Center);
    }

    // Parte de la dona
    private static void FillRingSector(ICanvas canvas, float cx, float cy, float inner, float outer,
        float startDeg, float endDeg, Color color)
    {
        var path = new PathF();
        int steps = Math.Max(2, (int)Math.Ceiling((endDeg - startDeg) / 3));
        for (int i = 0; i <= steps; i++)
        {
            double a = (startDeg + (endDeg - startDeg) * i / steps) * Math.PI / 180;
            var p = new PointF(cx + outer * (float)Math.Cos(a), cy + outer * (float)Math.Sin(a));
            if (i == 0) path.MoveTo(p); else path.LineTo(p);
        }
        for (int i = steps; i >= 0; i--)
        {
            double a = (startDeg + (endDeg - startDeg) * i / steps) * Math.PI / 180;
            path.LineTo(cx + inner * (float)Math.Cos(a), cy + inner * (float)Math.Sin(a));
        }
        path.Close();
        canvas.FillColor = color;
        canvas.FillPath(path);
    }

    // Gráfico de barras
    private void DrawBarChart(ICanvas canvas, RectF area)
    {
        canvas.FontColor = TextColor;
        canvas.FontSize = 18;
        canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
        canvas.DrawString("Libros por género", area.X, area.Y + 6, area.Width, 30,
            HorizontalAlignment.Left, VerticalAlignment.Center);
        canvas.Font = Microsoft.Maui.Graphics.Font.Default;

        if (BooksByGenre.Count == 0)
        {
            canvas.FontColor = MutedText;
            canvas.FontSize = 14;
            canvas.DrawString("Aún no hay libros para graficar.", area.X, area.Y + BarTitleHeight, area.Width, 30,
                HorizontalAlignment.Left, VerticalAlignment.Center);
            return;
        }

        int max = BooksByGenre.Values.Max();
        float labelW = Math.Min(110, area.Width * 0.32f);
        float countW = 30;
        float barMaxW = area.Width - labelW - countW - 12;
        float y = area.Y + BarTitleHeight;
        var palette = new[] { Primary, Secondary, ReadColor, Color.FromArgb("#A0522D"), Color.FromArgb("#B8860B") };
        int idx = 0;

        foreach (var (genre, count) in BooksByGenre)
        {
            canvas.FontColor = TextColor;
            canvas.FontSize = 13;
            canvas.DrawString(genre, area.X, y, labelW - 6, BarRowHeight - 8,
                HorizontalAlignment.Left, VerticalAlignment.Center);

            canvas.FillColor = Track;
            canvas.FillRoundedRectangle(area.X + labelW, y + 4, barMaxW, BarRowHeight - 16, 6);

            float w = Math.Max(8, barMaxW * count / max);
            canvas.FillColor = palette[idx++ % palette.Length];
            canvas.FillRoundedRectangle(area.X + labelW, y + 4, w, BarRowHeight - 16, 6);

            canvas.FontColor = TextColor;
            canvas.FontSize = 14;
            canvas.DrawString(count.ToString(), area.X + labelW + barMaxW + 8, y, countW, BarRowHeight - 8,
                HorizontalAlignment.Left, VerticalAlignment.Center);
            y += BarRowHeight;
        }
    }
}
