namespace ProyectoFinal_CandelariaPereyra.Helpers;

// Mensajes al usuario
public static class DialogHelper
{
    private static Page? CurrentPage => Shell.Current?.CurrentPage ?? Application.Current?.Windows.FirstOrDefault()?.Page;

    public static async Task ShowSuccessAsync(string message)
    {
        if (CurrentPage is { } page)
            await page.DisplayAlertAsync("✅ Listo", message, "OK");
    }

    public static async Task ShowErrorAsync(string message)
    {
        if (CurrentPage is { } page)
            await page.DisplayAlertAsync("⚠️ Error", message, "OK");
    }

    public static async Task<bool> ConfirmAsync(string title, string message, string accept = "Sí", string cancel = "No")
    {
        if (CurrentPage is { } page)
            return await page.DisplayAlertAsync(title, message, accept, cancel);
        return false;
    }
}
