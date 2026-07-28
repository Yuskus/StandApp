using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace StandApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly DispatcherTimer timer = new();

    private WindowState _previousState = WindowState.Normal;

    public MainWindow()
    {
        InitializeComponent();
        InitializeTimer();
    }

    private void Window_StateChanged(object sender, EventArgs e)
    {
        if (WindowState == WindowState.Minimized)
        {
            Hide();
            MyNotifyIcon.Visibility = Visibility.Visible;
            ShowInTaskbar = false; // Убираем с панели задач
        }
        else
        {
            _previousState = WindowState; // Сохраняем текущее состояние (Normal или Maximized)
        }
    }

    private void OnTrayClick(object sender, RoutedEventArgs e)
    {
        ShowInTaskbar = true; // Возвращаем на панель задач
        Show(); // Показываем окно
        WindowState = _previousState; // Восстанавливаем предыдущее состояние
        Activate(); // Фокусируем
        Topmost = true; // На передний план
        Focus(); // Гарантируем фокус
    }

    private void InitializeTimer()
    {
        timer.Tick += (o, e) =>
        {
            timer.Stop();
            ShowAlert();
        };
    }

    private void StartTimer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button &&
        int.TryParse(button.Tag.ToString(), out int minutes))
        {
            timer.Interval = TimeSpan.FromMinutes(minutes);
            //timer.Interval = TimeSpan.FromSeconds(5);
            timer.Start();

            WindowState = WindowState.Minimized;
            Hide();
            MyNotifyIcon.Visibility = Visibility.Visible;
        }
    }

    private void ShowAlert()
    {
        var alert = new AlertWindow();
        alert.ShowDialog();

        ShowInTaskbar = true;
        Show();
        WindowState = _previousState;
        Activate();
        Topmost = true;
        Focus();

        var opacity = alert.Opacity;
        alert.Opacity = 0.99;
        alert.Opacity = opacity;
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        timer.Stop();
        MyNotifyIcon.Dispose();
        Application.Current.Shutdown();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        timer.Stop();
        MyNotifyIcon?.Dispose(); // Защита от null
        base.OnClosing(e);
    }
}