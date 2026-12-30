using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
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
                ? "DIVINA готова к первому запуску"
                : "Файлы программы не найдены. Переустановите пакет DIVINA.";
    }

    private static string Hash(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }

    private void SyncInstalledCopy()
    {
        if (!File.Exists(BundledIslandExe))
            throw new FileNotFoundException("В комплекте лаунчера отсутствует DIVINA.exe", BundledIslandExe);

        Directory.CreateDirectory(InstallDirectory);
        if (!File.Exists(IslandExe) || !Hash(BundledIslandExe).Equals(Hash(IslandExe), StringComparison.Ordinal))
        {
            var temporary = IslandExe + ".new";
            File.Copy(BundledIslandExe, temporary, overwrite: true);
            File.Move(temporary, IslandExe, overwrite: true);
        }
    }

    private void Launch_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            SyncInstalledCopy();
            Process.Start(new ProcessStartInfo(IslandExe) { UseShellExecute = true });
            StatusText.Text = "DIVINA синхронизирована и запущена";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Ошибка запуска: " + ex.Message;
        }
    }

    private void Repair_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            SyncInstalledCopy();
            StatusText.Text = "Установленная копия обновлена и проверена по SHA-256";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Не удалось восстановить DIVINA: " + ex.Message;
        }
    }

    private void Verify_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var sourceExists = File.Exists(BundledIslandExe);
            var installedExists = File.Exists(IslandExe);
            if (!sourceExists)
            {
                StatusText.Text = "Проверка невозможна: DIVINA.exe отсутствует в пакете лаунчера";
                return;
            }

            var sourceHash = Hash(BundledIslandExe);
            var installedHash = installedExists ? Hash(IslandExe) : null;
            StatusText.Text = !installedExists
                ? "Пакет найден. Установленная копия отсутствует, нажмите «Запустить»."
                : sourceHash == installedHash
                    ? "Проверка SHA-256 пройдена: установленная копия совпадает с пакетом."
                    : "Обнаружена старая или повреждённая копия. Нажмите «Обновить / восстановить».";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Ошибка проверки: " + ex.Message;
        }
    }

    private void Folder_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(InstallDirectory);
        Process.Start(new ProcessStartInfo("explorer.exe", InstallDirectory) { UseShellExecute = true });
    }
}