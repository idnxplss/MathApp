using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using MathApp.Models;

namespace MathApp;

public partial class ReviewWindow : Window
{
    public ReviewWindow(Question question)
    {
        InitializeComponent();
        QuestionText.Text = question.Text;

        if (!string.IsNullOrEmpty(question.ImagePath))
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string fullPath = Path.Combine(baseDir, question.ImagePath.Replace('/', '\\'));

            if (File.Exists(fullPath))
            {
                ReviewImage.Source = new BitmapImage(new Uri(fullPath, UriKind.Absolute));
                ReviewImage.Visibility = Visibility.Visible;
            }
            else
            {
                ReviewImage.Source = null;
                ReviewImage.Visibility = Visibility.Collapsed;
            }
        }
        else
        {
            ReviewImage.Source = null;
            ReviewImage.Visibility = Visibility.Collapsed;
        }
    }

    private void BackToAnswers_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}