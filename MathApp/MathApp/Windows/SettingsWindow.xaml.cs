using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using MathApp.Services;

namespace MathApp;

public partial class SettingsWindow : Window
{
    private readonly QuestionGenerator _generator = new();

    public SettingsWindow()
    {
        InitializeComponent();

        foreach (var topic in _generator.GetTopics())
        {
            var cb = new CheckBox
            {
                Content = topic,
                FontSize = 16,
                Margin = new Thickness(5, 3, 5, 3)
            };
            TopicsList.Items.Add(cb);
        }
    }

    private void StartTest_Click(object sender, RoutedEventArgs e)
    {
        var selectedTopics = new List<string>();

        foreach (var item in TopicsList.Items)
        {
            if (item is CheckBox cb && cb.IsChecked == true)
                selectedTopics.Add(cb.Content.ToString()!);
        }

        if (selectedTopics.Count == 0)
        {
            MessageBox.Show("Выберите хотя бы одну тему!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        int count = int.Parse(((ComboBoxItem)CountCombo.SelectedItem).Content.ToString()!);

        var qWindow = new QuestionWindow(selectedTopics, count);
        qWindow.Show();
        Close();
    }
}