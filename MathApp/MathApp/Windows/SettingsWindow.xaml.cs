using MathApp.Models;
using MathApp.Services;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace MathApp
{
    public partial class SettingsWindow : Window
    {
        private QuestionGenerator _generator;

        public SettingsWindow()
        {
            InitializeComponent();

           
            string path = AppDomain.CurrentDomain.BaseDirectory + "questions.txt";
            IDataReader reader = new FileDataReader(path);
            _generator = new QuestionGenerator(reader);

            List<string> topics = _generator.GetTopics();
            foreach (string topic in topics)
            {
                CheckBox cb = new CheckBox();
                cb.FontSize = 16;
                cb.Margin = new Thickness(5, 3, 5, 3);

                TextBlock tb = new TextBlock();
                tb.Text = topic;
                tb.IsHitTestVisible = false;
                cb.Content = tb;

                if (TestSettings.SelectedTopics.Contains(topic))
                    cb.IsChecked = true;

                TopicsList.Items.Add(cb);
            }

            if (TestSettings.QuestionCount >= 5 && TestSettings.QuestionCount <= 8)
                CountCombo.SelectedIndex = TestSettings.QuestionCount - 5;
        }

        private void SaveSettings_Click(object sender, RoutedEventArgs e)
        {
            List<string> selectedTopics = new List<string>();

            foreach (object item in TopicsList.Items)
            {
                CheckBox cb = item as CheckBox;
                if (cb != null && cb.IsChecked == true)
                {
                    TextBlock tb = cb.Content as TextBlock;
                    if (tb != null)
                        selectedTopics.Add(tb.Text);
                }
            }

            if (selectedTopics.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одну тему!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ComboBoxItem selectedItem = CountCombo.SelectedItem as ComboBoxItem;
            int count = int.Parse(selectedItem.Content.ToString());

            TestSettings.SelectedTopics = selectedTopics;
            TestSettings.QuestionCount = count;

            Close();
        }
    }
}