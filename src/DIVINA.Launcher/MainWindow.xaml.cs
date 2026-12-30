using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Windows;

namespace Divina.Launcher;

public partial class MainWindow : Window
{
    private const string AppVersion = "0.1.0";
    private string InstallDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DIVINA");
    private string IslandExe => Path.Combine(InstallDirectory, "DIVINA.exe");
    private string BundledIslandExe => Path.Combine(AppContext.BaseDirectory, "DIVINA.exe");

    public MainWindow()
    {
        InitializeComponent();
        VersionText.Text = $"VERSION  {AppVersion}";
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        StatusText.Text = File.Exists(IslandExe)
            ? "DIVINA установлена и готова к запуску"
            : File.Exists(BundledIslandExe)
                ? "Пакет готов. DIVINA установится при первом запуске."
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
            StatusText.Text = "DIVINA синхронизирована. Остров запускается.";
        }
        catch (Exception ex)
        {
            StatusText.Text = "Не удалось запустить DIVINA: " + ex.Message;
        }
    }

    private void Repair_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            SyncInstalledCopy();
            StatusText.Text = "Восстановление завершено. Контрольная сумма SHA-256 совпадает.";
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
            if (!File.Exists(BundledIslandExe))
            {
                StatusText.Text = "Проверка невозможна: DIVINA.exe отсутствует в пакете.";
                return;
            }

            var installedExists = File.Exists(IslandExe);
            if (!installedExists)
            {
                StatusText.Text = "Пакет найден. Установленная копия появится при первом запуске.";
                return;
            }

            StatusText.Text = Hash(BundledIslandExe) == Hash(IslandExe)
                ? "Проверка SHA-256 пройдена. Файлы совпадают."
                : "Найдена устаревшая копия. Нажмите «Обновить / восстановить».";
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