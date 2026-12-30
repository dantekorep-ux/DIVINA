using System.Diagnostics;
using System.IO;
using System.Windows;

namespace Divina.Launcher;

public partial class MainWindow : Window
{
    private string InstallDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DIVINA");
    private string IslandExe => Path.Combine(InstallDirectory, "DIVINA.exe");
    private string BundledIslandExe => Path.Combine(AppContext.BaseDirectory, "DIVINA.exe");

    public MainWindow()
    {
        InitializeComponent();
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        StatusText.Text = File.Exists(IslandExe)
            ? "DIVINA установлена и готова к запуску"
            : File.Exists(BundledIslandExe)
                ? "DIVINA готова к установке"
                : "Файлы программы не найдены рядом с лаунчером";
    }

    private void Launch_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!File.Exists(IslandExe))
            {
                if (!File.Exists(BundledIslandExe))
                {
                    StatusText.Text = "DIVINA.exe не найден рядом с лаунчером. Скачайте полный пакет из GitHub Actions.";
                    return;
                }

                Directory.CreateDirectory(InstallDirectory);
                File.Copy(BundledIslandExe, IslandExe, overwrite: true);
            }

            Process.Start(new ProcessStartInfo(IslandExe) { UseShellExecute = true });
            StatusText.Text = "DIVINA установлена и запущена";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Не удалось установить или запустить DIVINA: " + ex.Message;
        }
    }

    private void Verify_Click(object sender, RoutedEventArgs e)
    {
        var sourceExists = File.Exists(BundledIslandExe);
        var installedExists = File.Exists(IslandExe);
        StatusText.Text = $"Проверка файлов: пакет рядом — {(sourceExists ? "найден" : "нет")}; установленная копия — {(installedExists ? "найдена" : "нет")}. Проверка SHA-256 будет добавлена в следующем этапе.";
    }

    private void Folder_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(InstallDirectory);
        Process.Start(new ProcessStartInfo("explorer.exe", InstallDirectory) { UseShellExecute = true });
    }
}
