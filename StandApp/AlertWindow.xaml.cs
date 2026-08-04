using System.IO;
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

        var filepaths = GetFiles();

        if (filepaths.Length > 0)
        {
            AddTextblock("Случайные упражнения:");

            foreach (var filepath in filepaths)
            {
                var exercise = GetRandomExercise(filepath);

                AddTextblock(exercise);
            }
        }
        else
        {
            AddTextblock("Упражнения не найдены в вашей папке. " +
                "Вы всегда можете заполнить её, а пока встаньте и потянитесь :)");
        }

        Loaded += (s, e) =>
        {
            Activate();
            SystemSounds.Exclamation.Play();
        };
    }

    public string[] GetFiles()
    {
        try
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            string userDataFullPath = Path.Combine(basePath, "UserData");

            if (!Directory.Exists(userDataFullPath))
            {
                return [];
            }

            string[] files = Directory.GetFiles(userDataFullPath, "*.txt", SearchOption.TopDirectoryOnly);

            return files.Select(f => Path.GetRelativePath(basePath, f)).ToArray();
        }
        catch (Exception ex)
        {
            AddTextblock($"Ошибка поиска файлов: {ex.Message}");
            return [];
        }
    }

    public static string GetRandomExercise(string relativeFilepath)
    {
        try
        {
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativeFilepath);

            if (!File.Exists(fullPath))
            {
                return $"Файл не найден: {relativeFilepath}";
            }

            string fileContent = File.ReadAllText(fullPath);
            
            var exercises = fileContent.Split(
                [ "===" ],
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (exercises.Length == 0)
            {
                return "[В файле нет упражнений]";
            }

            string selectedExercise = exercises[Random.Shared.Next(exercises.Length)];

            return string.IsNullOrWhiteSpace(selectedExercise)
                ? "[Пустое упражнение]"
                : selectedExercise;
        }
        catch (Exception ex)
        {
            return $"Не удалось прочитать файл '{relativeFilepath}': {ex.Message}";
        }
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
