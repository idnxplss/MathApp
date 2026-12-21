using System.Windows;
using MathApp.Models;

namespace MathApp;

public partial class AnswersWindow : Window
{
    private readonly TestSession _session;

    public AnswersWindow(TestSession session)
    {
        InitializeComponent();
        _session = session;

        for (int i = 0; i < _session.Questions.Count; i++)
        {
            var q = _session.Questions[i];
            AnswersList.Items.Add($"{i + 1}. {q.Text}  —  {q.Answer}");
        }
    }

    private void AnswersList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (AnswersList.SelectedIndex < 0) return;

        _session.CurrentIndex = AnswersList.SelectedIndex;

        var questionWindow = new QuestionWindow(_session);
        questionWindow.Show();
        this.Close();
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        var main = new MainWindow();
        main.Show();
        this.Close();
    }
}