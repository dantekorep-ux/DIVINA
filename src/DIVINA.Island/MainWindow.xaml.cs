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
    private static readonly TimeSpan FocusDuration = TimeSpan.FromMinutes(25);
    private bool _expanded;
    private bool _focusEnabled;
    private DateTime _focusEndsAt;
    private readonly DispatcherTimer _idleTimer = new() { Interval = TimeSpan.FromSeconds(7) };
    private readonly DispatcherTimer _focusTimer = new() { Interval = TimeSpan.FromSeconds(1) };

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int valueSize);

    public MainWindow()
    {
        InitializeComponent();
        _idleTimer.Tick += (_, _) => Collapse();
        _focusTimer.Tick += (_, _) => UpdateFocusCountdown();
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
        CenterOnWorkArea(Width);
        Top = SystemParameters.WorkArea.Top + 10;
        Opacity = 0;
        BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(420))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        });
    }

    private void CenterOnWorkArea(double width)
    {
        var area = SystemParameters.WorkArea;
        Left = area.Left + (area.Width - width) / 2;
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
        Width = 438;
        CenterOnWorkArea(Width);
        Shell.CornerRadius = new CornerRadius(25);
        ExpandButton.Content = "⌃";
        StatusText.Text = _focusEnabled ? GetFocusLabel() : "Панель управления";

        BeginAnimation(HeightProperty, new DoubleAnimation(ActualHeight, 148, TimeSpan.FromMilliseconds(250))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            FillBehavior = FillBehavior.HoldEnd
        });
        ExpandedContent.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(190))
        {
            BeginTime = TimeSpan.FromMilliseconds(65),
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        });
    }

    private void Collapse()
    {
        _idleTimer.Stop();
        if (!_expanded) return;
        _expanded = false;
        ExpandedContent.BeginAnimation(OpacityProperty, new DoubleAnimation(ExpandedContent.Opacity, 0, TimeSpan.FromMilliseconds(110)));
        ExpandedContent.IsHitTestVisible = false;
        ExpandRowAfterAnimation();
        Width = 392;
        CenterOnWorkArea(Width);
        Shell.CornerRadius = new CornerRadius(29);
        ExpandButton.Content = "⌄";
        StatusText.Text = _focusEnabled ? GetFocusLabel() : "Тихий остров";

        var animation = new DoubleAnimation(ActualHeight, 78, TimeSpan.FromMilliseconds(200))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut },
            FillBehavior = FillBehavior.Stop
        };
        animation.Completed += (_, _) =>
        {
            ExpandedRow.Height = new GridLength(0);
            Height = 78;
            ExpandedContent.BeginAnimation(OpacityProperty, null);
        };
        BeginAnimation(HeightProperty, animation);
    }

    private void ExpandRowAfterAnimation()
    {
        // Keep the expanded row during the closing animation to avoid a visible jump.
    }

    private void Focus_Click(object sender, RoutedEventArgs e)
    {
        if (_focusEnabled)
        {
            _focusEnabled = false;
            _focusTimer.Stop();
            FocusButton.Content = "◷   Фокус";
            StatusText.Text = "Фокус остановлен";
            return;
        }

        _focusEnabled = true;
        _focusEndsAt = DateTime.UtcNow + FocusDuration;
        FocusButton.Content = "Ⅱ   Стоп";
        _focusTimer.Start();
        UpdateFocusCountdown();
    }

    private string GetFocusLabel()
    {
        var remaining = _focusEndsAt - DateTime.UtcNow;
        if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;
        return $"Фокус · {remaining.Minutes:D2}:{remaining.Seconds:D2}";
    }

    private void UpdateFocusCountdown()
    {
        if (!_focusEnabled) return;
        var remaining = _focusEndsAt - DateTime.UtcNow;
        if (remaining <= TimeSpan.Zero)
        {
            _focusTimer.Stop();
            _focusEnabled = false;
            FocusButton.Content = "◷   Фокус";
            StatusText.Text = "Сессия фокуса завершена";
            System.Media.SystemSounds.Exclamation.Play();
            return;
        }

        StatusText.Text = GetFocusLabel();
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