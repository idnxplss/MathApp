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

            PrepareImages();
            LoadQuestion();
        }

        public QuestionWindow(TestSession session)
        {
            InitializeComponent();
            _session = session;
            PrepareImages();
            LoadQuestion();
        }

        private void PrepareImages()
        {
            foreach (var question in _session.Questions)
            {
                if (question.ImagePath.Length == 0 || question.Image != null)
                    continue;

                try
                {
                    using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, question.ImagePath));
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                    bitmap.Freeze();
                    question.Image = bitmap;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException
                    or FormatException or NotSupportedException or InvalidOperationException
                    or System.Runtime.InteropServices.COMException or OverflowException or OutOfMemoryException)
                {
                    throw new InvalidDataException(
                        $"Не удалось открыть изображение «{question.ImagePath}».\n" +
                        "Проверьте путь в questions.txt и права доступа. Если файл отсутствует или повреждён, восстановите его и снова запустите тест.", ex);
                }
            }
        }

        private void LoadQuestion()
        {
            Question q = _session.Questions[_session.CurrentIndex];
            QuestionText.Text = q.Text;

            
            QuestionImage.Source = q.Image;
            QuestionImage.Visibility = q.Image == null ? Visibility.Collapsed : Visibility.Visible;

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