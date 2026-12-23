using System.Collections.Generic;

namespace MathApp.Models
{
    public class TestSession
    {
        public List<Question> Questions { get; set; }
        public int CurrentIndex { get; set; }

        public TestSession()
        {
            Questions = new List<Question>();
            CurrentIndex = 0;
        }
    }
}