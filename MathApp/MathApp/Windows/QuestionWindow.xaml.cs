using MathApp.Models;
using MathApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MathApp;

public partial class QuestionWindow : Window
{
    private readonly TestSession _session;
    private readonly Button[] _optionButtons;
    public QuestionWindow(string type, int count)
    {
        InitializeComponent();
        _session = new TestSession(count);
        _session.Questions = new QuestionGenerator().Generate(type, count);
        _optionButtons = new[] { Option0, Option1, Option2, Option3 };
        LoadQuestion();
    }
    private void LoadQuestion()
    {
        var q = _session.Questions[_session.CurrentIndex];
        QuestionText.Text = q.Text;
        ProgressText.Text = $"Вопрос {_session.CurrentIndex + 1} из {_session.Questions.Count}";
        for (int i = 0; i < 4; i++)
        {
            _optionButtons[i].Content = q.Options[i];
            _optionButtons[i].Background = Brushes.LightGray;
        }
    }
    private void Option_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        int index = int.Parse(button.Tag.ToString()!);
        _session.UserAnswers[_session.CurrentIndex] = index;
        var q = _session.Questions[_session.CurrentIndex];
        foreach (var b in _optionButtons)
            b.Background = Brushes.LightGray;
        button.Background = index == q.CorrectIndex ? Brushes.LightGreen : Brushes.LightCoral;
    }
    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (_session.CurrentIndex > 0)
        {
            _session.CurrentIndex--;
            LoadQuestion();
        }
    }
    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (_session.CurrentIndex < _session.Questions.Count - 1)
        {
            _session.CurrentIndex++;
            LoadQuestion();
        }
        else
        {
            var results = new ResultsWindow(_session);
            results.ShowDialog();
            Close();
        }
    }
}
