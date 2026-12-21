using System.Collections.Generic;

namespace MathApp.Models;

public class TestSession
{
    public List<Question> Questions { get; set; } = new();
    public int CurrentIndex { get; set; } = 0;

    public TestSession(int count) { }
}