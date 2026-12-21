using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathApp.Models
{
    public static class TestSettings
    {
        public static List<string> SelectedTopics { get; set; }
        public static int QuestionCount { get; set; }

        static TestSettings()
        {
            SelectedTopics = new List<string>();
            QuestionCount = 5;
        }
    }
}
