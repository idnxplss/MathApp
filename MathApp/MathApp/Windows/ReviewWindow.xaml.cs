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

        ReviewImage.Source = question.Image;
        ReviewImage.Visibility = question.Image == null ? Visibility.Collapsed : Visibility.Visible;
    }

    private void BackToAnswers_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}