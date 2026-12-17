using System.Windows;
using System.Windows.Controls;

namespace MathApp;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
    }

    private void StartTest_Click(object sender, RoutedEventArgs e)
    { 
        string type = ((ComboBoxItem)TypeCombo.SelectedItem).Content.ToString()!;
        int count = int.Parse(((ComboBoxItem)CountCombo.SelectedItem).Content.ToString()!);
        
        var questionWindow = new QuestionWindow(type, count);

        questionWindow.Show();
        this.Close();
    }
}