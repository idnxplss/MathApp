namespace MathApp.Models;

public class Question
{
    public string Text { get; set; } = "";
    public string[] Options { get; set; } = Array.Empty<string>();
    public int CorrectIndex { get; set; }
    public string Explanation { get; set; } = "";
}
