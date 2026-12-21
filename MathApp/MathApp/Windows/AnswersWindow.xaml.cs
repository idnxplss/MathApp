using MathApp.Models;
using System.Windows;
using System.Windows.Input;

namespace MathApp
{
    public partial class AnswersWindow : Window
    {
        private TestSession _session;

        public AnswersWindow(TestSession session)
        {
            InitializeComponent();
            _session = session;
            AnswersList.ItemsSource = _session.Questions;
        }

        private void QuestionRow_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            FrameworkElement element = sender as FrameworkElement;
            if (element == null) return;

            Question q = element.DataContext as Question;
            if (q == null) return;

            ReviewWindow reviewWindow = new ReviewWindow(q);
            reviewWindow.ShowDialog();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            Close();
        }
    }
}