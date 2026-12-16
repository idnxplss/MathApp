namespace MathApp.Models;

public class TestSession
{
    public List<Question> Questions { get; set; } = new();
    public int[] UserAnswers { get; set; }
    public int CurrentIndex { get; set; } = 0;

    public TestSession(int count)
    {
        UserAnswers = new int[count];
        for (int i = 0; i < count; i++)
            UserAnswers[i] = -1;
    }
}
