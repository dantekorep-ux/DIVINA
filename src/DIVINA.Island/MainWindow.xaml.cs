using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Divina.Island;

public partial class MainWindow : Window
{
    private const int DwmwaSystemBackdropType = 38;
    private const int DwmSystemBackdropTransient = 3;
    private bool _expanded;
    private bool _focusEnabled;
    private readonly DispatcherTimer _idleTimer = new() { Interval = TimeSpan.FromSeconds(7) };
    private readonly DispatcherTimer _focusTimer = new() { Interval = TimeSpan.FromMinutes(25) };

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int valueSize);

    public MainWindow()
    {
        InitializeComponent();
        _idleTimer.Tick += (_, _) => Collapse();
        _focusTimer.Tick += (_, _) =>
        {
            _focusTimer.Stop();
            _focusEnabled = false;
            FocusButton.Content = "◷   Фокус";
            StatusText.Text = "Сессия фокуса завершена";
            System.Media.SystemSounds.Exclamation.Play();
        };
    }

    private void Window_SourceInitialized(object? sender, EventArgs e)
    {
        try
        {
            var handle = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            var backdrop = DwmSystemBackdropTransient;
            _ = DwmSetWindowAttribute(handle, DwmwaSystemBackdropType, ref backdrop, sizeof(int));
        }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        var workArea = SystemParameters.WorkArea;
        Left = workArea.Left + (workArea.Width - Width) / 2;
        Top = workArea.Top + 10;
        Opacity = 0;
        BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(420))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        });
    }

    private void Window_MouseEnter(object sender, MouseEventArgs e) => _idleTimer.Stop();

    private void Window_MouseLeave(object sender, MouseEventArgs e)
    {
        if (_expanded) _idleTimer.Start();
    }

    private void ExpandButton_Click(object sender, RoutedEventArgs e)
    {
        if (_expanded) Collapse();
        else Expand();
    }

    private void Expand()
    {
        _expanded = true;
        _idleTimer.Stop();
        ExpandedContent.IsHitTestVisible = true;
        ExpandedRow.Height = new GridLength(58);
        var workArea = SystemParameters.WorkArea;
        Width = 438;
        Left = workArea.Left + (workArea.Width - Width) / 2;
        Shell.CornerRadius = new CornerRadius(25);
        ExpandButton.Content = "⌃";
        StatusText.Text = _focusEnabled ? "Режим фокуса активен" : "Панель управления";
        BeginAnimation(HeightProperty, new DoubleAnimation(78, 148, TimeSpan.FromMilliseconds(240))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            FillBehavior = FillBehavior.HoldEnd
        });
        ExpandedContent.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(190))
        {
            BeginTime = TimeSpan.FromMilliseconds(70)
        });
    }

    private void Collapse()
    {
        _idleTimer.Stop();
        if (!_expanded) return;
        _expanded = false;
        ExpandedContent.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(110)));
        ExpandedContent.IsHitTestVisible = false;
        ExpandedRow.Height = new GridLength(0);
        Width = 392;
        var workArea = SystemParameters.WorkArea;
        Left = workArea.Left + (workArea.Width - Width) / 2;
        Shell.CornerRadius = new CornerRadius(29);
        ExpandButton.Content = "⌄";
        StatusText.Text = _focusEnabled ? "Режим фокуса активен" : "Тихий остров";
        BeginAnimation(HeightProperty, new DoubleAnimation(148, 78, TimeSpan.FromMilliseconds(190))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            FillBehavior = FillBehavior.Stop
        });
        Height = 78;
    }

    private void Focus_Click(object sender, RoutedEventArgs e)
    {
        _focusEnabled = !_focusEnabled;
        if (_focusEnabled)
        {
            _focusTimer.Start();
            FocusButton.Content = "Ⅱ   Стоп";
            StatusText.Text = "Фокус · 25 минут";
        }
        else
        {
            _focusTimer.Stop();
            FocusButton.Content = "◷   Фокус";
            StatusText.Text = "Фокус остановлен";
        }
    }

    private void Music_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Медиа-интеграция · следующий этап";
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Настройки · следующий этап";
    }

    protected override void OnClosed(EventArgs e)
    {
        _idleTimer.Stop();
        _focusTimer.Stop();
        base.OnClosed(e);
    }
}