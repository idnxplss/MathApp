namespace MathApp.Models;

public class Question
{
    public string Text { get; set; } = "";
    public string Answer { get; set; } = "";
    public System.Windows.Media.Imaging.BitmapSource? Image { get; set; }
    public string ImagePath { get; set; } = "";
}