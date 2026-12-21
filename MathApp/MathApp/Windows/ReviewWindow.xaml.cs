using MathApp.Models;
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

namespace MathApp
{
    public partial class ReviewWindow : Window
    {
        public ReviewWindow(Question question)
        {
            InitializeComponent();
            QuestionText.Text = question.Text;
        }

        private void BackToAnswers_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
