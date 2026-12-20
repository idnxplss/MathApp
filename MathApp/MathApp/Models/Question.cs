namespace MathApp.Models
{
    public class Question
    {
        public string Text { get; set; }
        public string Answer { get; set; }

        public Question()
        {
            Text = "";
            Answer = "";
        }
    }
}