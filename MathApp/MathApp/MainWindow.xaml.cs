using MathApp.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MathApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            WithQuestionData(() => new SettingsWindow().ShowDialog());
        }

        private void WithQuestionData(Action action)
        {
            try
            {
                action();
            }
            catch (System.IO.InvalidDataException ex)
            {
                MessageBox.Show(this, ex.Message, "Проверка заданий", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (TestSettings.SelectedTopics.Count == 0)
            {
                MessageBox.Show("Сначала настройте тест: выберите хотя бы одну тему.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            WithQuestionData(() =>
            {
                var window = new QuestionWindow(TestSettings.SelectedTopics, TestSettings.QuestionCount);
                window.Show();
                Close();
            });
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
