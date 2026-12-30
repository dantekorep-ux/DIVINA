using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Divina.Island;

public partial class MainWindow : Window
{
    private bool _expanded;
    private bool _focusEnabled;
    private readonly DispatcherTimer _idleTimer = new() { Interval = TimeSpan.FromSeconds(6) };
    private readonly DispatcherTimer _focusTimer = new() { Interval = TimeSpan.FromMinutes(25) };

    public MainWindow()
    {
        InitializeComponent();
        _idleTimer.Tick += (_, _) => Collapse();
        _focusTimer.Tick += (_, _) =>
        {
            _focusTimer.Stop();
            _focusEnabled = false;
            FocusButton.Content = "◷  Фокус";
            StatusText.Text = "Сессия фокуса завершена";
            System.Media.SystemSounds.Exclamation.Play();
        };
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        Top = 12;
        Opacity = 0;
        BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(380))
        {
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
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
        ExpandedContent.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)));
        ExpandedRow.Height = new GridLength(58);
        Height = 142;
        Width = 430;
        Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        Shell.CornerRadius = new CornerRadius(24);
        ExpandButton.Content = "⌃";
        StatusText.Text = _focusEnabled ? "Режим фокуса активен" : "Панель управления";
    }

    private void Collapse()
    {
        _idleTimer.Stop();
        _expanded = false;
        ExpandedContent.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(120)));
        ExpandedContent.IsHitTestVisible = false;
        ExpandedRow.Height = new GridLength(0);
        Height = 76;
        Width = 390;
        Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        Shell.CornerRadius = new CornerRadius(28);
        ExpandButton.Content = "⌄";
        StatusText.Text = _focusEnabled ? "Режим фокуса активен" : "Тихий остров";
    }

    private void Focus_Click(object sender, RoutedEventArgs e)
    {
        _focusEnabled = !_focusEnabled;
        if (_focusEnabled)
        {
            _focusTimer.Start();
            FocusButton.Content = "Ⅱ  Пауза";
            StatusText.Text = "Фокус · 25 минут";
        }
        else
        {
            _focusTimer.Stop();
            FocusButton.Content = "◷  Фокус";
            StatusText.Text = "Фокус приостановлен";
        }
    }

    private void Music_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Медиа-интеграция готовится";
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Параметры появятся в следующей версии";
    }
}