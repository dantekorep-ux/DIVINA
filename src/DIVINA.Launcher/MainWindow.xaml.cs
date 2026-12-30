using System.Diagnostics;
using System.IO;
using System.Windows;
namespace Divina.Launcher;
public partial class MainWindow : Window
{
    private string InstallDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DIVINA");
    private string IslandExe => Path.Combine(InstallDirectory, "DIVINA.exe");
    public MainWindow() { InitializeComponent(); RefreshStatus(); }
    private void RefreshStatus() => StatusText.Text = File.Exists(IslandExe) ? "DIVINA установлена и готова к запуску" : "DIVINA пока не установлена. Выберите папку с опубликованной версией.";
    private void Launch_Click(object sender, RoutedEventArgs e)
    {
        if (!File.Exists(IslandExe)) { StatusText.Text = "Файл DIVINA.exe не найден. Установите приложение из официального релиза."; return; }
        try { Process.Start(new ProcessStartInfo(IslandExe) { UseShellExecute = true }); StatusText.Text = "DIVINA запущена"; }
        catch (Exception ex) { StatusText.Text = "Ошибка запуска: " + ex.Message; }
    }
    private void Verify_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = File.Exists(IslandExe) ? "Основной файл найден. Полная проверка хэшей появится в следующем обновлении." : "Основной файл отсутствует.";
    }
    private void Folder_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(InstallDirectory);
        Process.Start(new ProcessStartInfo("explorer.exe", InstallDirectory) { UseShellExecute = true });
    }
}
