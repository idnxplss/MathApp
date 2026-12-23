using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using MathApp.Models;
using MathApp.Services;

namespace MathApp
{
    public partial class QuestionWindow : Window
    {
        private TestSession _session;

       
        public QuestionWindow(List<string> types, int count)
        {
            InitializeComponent();

            
            string path = AppDomain.CurrentDomain.BaseDirectory + "questions.txt";

            
            IDataReader reader = new FileDataReader(path);
            QuestionGenerator generator = new QuestionGenerator(reader);

            
            _session = new TestSession();
            _session.Questions = generator.Generate(types, count);
            _session.CurrentIndex = 0;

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
            Question q = _session.Questions[_session.CurrentIndex];
            QuestionText.Text = q.Text;

            
            if (q.ImagePath != "")
            {
                string fullPath = AppDomain.CurrentDomain.BaseDirectory + q.ImagePath;

                if (File.Exists(fullPath))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(fullPath);
                    bitmap.EndInit();

                    QuestionImage.Source = bitmap;
                    QuestionImage.Visibility = Visibility.Visible;
                }
                else
                {
                    QuestionImage.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                QuestionImage.Visibility = Visibility.Collapsed;
            }

            ProgressText.Text = "Задание " + (_session.CurrentIndex + 1) + " из " + _session.Questions.Count;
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
                AnswersWindow answersWindow = new AnswersWindow(_session);
                answersWindow.ShowDialog();
                Close();
            }
        }
    }
}