using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using MathApp.Models;
using MathApp.Services;

namespace MathApp;

public partial class QuestionWindow : Window
{
    private readonly TestSession _session;

    public QuestionWindow(string type, int count)
    {
        InitializeComponent();

        _session = new TestSession(count);
        var types = new List<string> { type };
        _session.Questions = new QuestionGenerator().Generate(types, count);

        LoadQuestion();
    }

    public QuestionWindow(List<string> types, int count)
    {
        InitializeComponent();

        _session = new TestSession(count);
        _session.Questions = new QuestionGenerator().Generate(types, count);

        LoadQuestion();
    }

    public QuestionWindow(TestSession session)
    {
        InitializeComponent();
        _session = session;
        LoadQuestion();
    }

    private void LoadQuestion()
    {
        var q = _session.Questions[_session.CurrentIndex];
        QuestionText.Text = q.Text;

        if (!string.IsNullOrEmpty(q.ImagePath))
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string fullPath = Path.Combine(baseDir, q.ImagePath.Replace('/', '\\'));

            if (File.Exists(fullPath))
            {
                QuestionImage.Source = new BitmapImage(new Uri(fullPath, UriKind.Absolute));
                QuestionImage.Visibility = Visibility.Visible;
            }
            else
            {
                QuestionImage.Source = null;
                QuestionImage.Visibility = Visibility.Collapsed;
            }
        }
        else
        {
            QuestionImage.Source = null;
            QuestionImage.Visibility = Visibility.Collapsed;
        }

        ProgressText.Text = $"Вопрос {_session.CurrentIndex + 1} из {_session.Questions.Count}";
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
            var answersWindow = new AnswersWindow(_session);
            answersWindow.Show();
            this.Close();
        }
    }
}