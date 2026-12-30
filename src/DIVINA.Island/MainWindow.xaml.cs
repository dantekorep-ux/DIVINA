using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;
namespace Divina.Island;
public partial class MainWindow : Window
{
    private bool _expanded;
    private readonly DispatcherTimer _idleTimer = new() { Interval = TimeSpan.FromSeconds(4) };
    public MainWindow()
    {
        InitializeComponent();
        _idleTimer.Tick += (_, _) => { _idleTimer.Stop(); if (_expanded) Collapse(); };
    }
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        Top = 14;
        Opacity = 0;
        var fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(420)) { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };
        BeginAnimation(OpacityProperty, fade);
    }
    private void Window_MouseEnter(object sender, MouseEventArgs e) => _idleTimer.Stop();
    private void Window_MouseLeave(object sender, MouseEventArgs e) { if (_expanded) _idleTimer.Start(); }
    private void ExpandButton_Click(object sender, RoutedEventArgs e)
    {
        _expanded = !_expanded;
        if (_expanded) Expand(); else Collapse();
    }
    private void Expand()
    {
        Height = 190; Width = 430; Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        Shell.CornerRadius = new CornerRadius(25);
        StatusText.Text = "Остров готов к работе";
        var panel = new System.Windows.Controls.StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 12, 0, 0) };
        foreach (var item in new[] { ("Музыка", "♪"), ("Фокус", "◷"), ("Настройки", "⚙") })
        {
            var button = new System.Windows.Controls.Button { Content = item.Item2 + "  " + item.Item1, MinWidth = 105 };
            button.Click += (_, _) => StatusText.Text = item.Item1 + " · скоро";
            panel.Children.Add(button);
        }
        if (Shell.Child is Grid grid) { grid.Children.Clear(); grid.Children.Add(panel); }
        _idleTimer.Start();
    }
    private void Collapse()
    {
        _idleTimer.Stop(); _expanded = false; Height = 82; Width = 390; Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
        Shell.CornerRadius = new CornerRadius(30);
        // Restore compact content after the expanded view.
        var compact = new System.Windows.Controls.Grid();
        compact.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition { Width = System.Windows.Controls.GridLength.Auto });
        compact.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition { Width = new System.Windows.Controls.GridLength(1, System.Windows.Controls.GridUnitType.Star) });
        compact.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition { Width = System.Windows.Controls.GridLength.Auto });
        var logo = new System.Windows.Controls.Border { Width = 34, Height = 34, CornerRadius = new CornerRadius(17), Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(143,29,58)), Child = new System.Windows.Controls.TextBlock { Text = "D", FontFamily = new System.Windows.Media.FontFamily("Georgia"), FontSize = 23, FontWeight = FontWeights.Bold, Foreground = System.Windows.Media.Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } };
        var labels = new System.Windows.Controls.StackPanel { Margin = new Thickness(12,0,0,0), VerticalAlignment = VerticalAlignment.Center };
        labels.Children.Add(new System.Windows.Controls.TextBlock { Text = "DIVINA", Foreground = System.Windows.Media.Brushes.White, FontSize = 13, FontWeight = FontWeights.SemiBold });
        labels.Children.Add(new System.Windows.Controls.TextBlock { Text = "The quiet island", Foreground = System.Windows.Media.Brushes.LightGray, FontSize = 10 });
        var btn = new System.Windows.Controls.Button { Content = "⌄", Width = 38, Height = 38 };
        btn.Click += ExpandButton_Click;
        compact.Children.Add(logo); System.Windows.Controls.Grid.SetColumn(labels,1); compact.Children.Add(labels); System.Windows.Controls.Grid.SetColumn(btn,2); compact.Children.Add(btn);
        Shell.Child = compact;
    }
}
