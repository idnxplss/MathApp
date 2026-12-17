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

namespace MathApp;

public partial class ResultsWindow : Window
{
    public ResultsWindow(TestSession session)
    {
        InitializeComponent();
        int correct = 0;
        for (int i = 0; i < session.Questions.Count; i++)
        {
            if (session.UserAnswers[i] == session.Questions[i].CorrectIndex)
                correct++;
        }
        ResultText.Text = $"Вы ответили правильно на {correct} из {session.Questions.Count}";
    }
    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}

