using System.Media;
using System.Windows;
using System.Windows.Controls;

namespace StandApp;

/// <summary>
/// Логика взаимодействия для AlertWindow.xaml
/// </summary>
public partial class AlertWindow : Window
{
    public AlertWindow()
    {
        InitializeComponent();

        AddTextblock(AbsAndStretch.Before.ToUpper() + AbsAndStretch.List.GetRandom());

        AddTextblock(Back.Before.ToUpper() + Back.List.GetRandom());

        AddTextblock(Arms.Before.ToUpper() + Arms.List.GetRandom());

        AddTextblock(Legs.Before.ToUpper() + Legs.List.GetRandom());

        Loaded += (s, e) =>
        {
            Activate();
            SystemSounds.Exclamation.Play();
        };
    }

    public void AddTextblock(string? text)
    {
        if (text == null)
            return;

        TextBlock textBlock = new()
        {
            Text = text,
            FontSize = 14,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(5, 5, 5, 15),
            FontWeight = FontWeights.SemiBold
        };

        ExercisesStackPanel.Children.Add(textBlock);
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true; // Закрывает ShowDialog
    }
}
