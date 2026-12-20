using MathApp.Models;

namespace MathApp.Services;


//нам не нужны правильные ответы и их выборка
//переделать надо полностью. просто чтобы был список тем и дальше сборка теста из него
//без правильных ответов и прочее, как презентация образец. в конце надо добавить возможность перейти к определенному заданию из теста
//также надо сделать, возможность выбрать по каким именно темам собрать тест
//сделай хотя бы шаблонный генератор в течение дня подправим его
//очень жду ответа
//очень очень
public class QuestionGenerator
{
    private readonly Random _rnd = new();

    public List<Question> Generate(string type, int count)
    {
        var list = new List<Question>();
        for (int i = 0; i < count; i++)
        {
            list.Add(type switch
            {
                "Значения sin/cos" => GenerateSinCos(),
                "Углы" => GenerateAngle(),
                "Тождества" => GenerateIdentity(),
                _ => GenerateSinCos()
            });
        }
        return list;
    }

    private Question GenerateSinCos()
    {
        int[] angles = { 0, 30, 45, 60, 90 };
        int a = angles[_rnd.Next(angles.Length)];
        bool isSin = _rnd.Next(2) == 0;

        string func = isSin ? "sin" : "cos";
        string correct = GetValue(func, a);

        var options = new List<string> { correct };
        while (options.Count < 4)
        {
            string fake = GetValue(func, angles[_rnd.Next(angles.Length)]);
            if (!options.Contains(fake))
                options.Add(fake);
        }

        options.Sort();
        int correctIndex = options.IndexOf(correct);

        return new Question
        {
            Text = $"Чему равно {func}({a}°)?",
            Options = options.ToArray(),
            CorrectIndex = correctIndex,
            Explanation = $"{func}({a}°) = {correct}"
        };
    }

    private string GetValue(string func, int angle)
    {
        if (func == "sin")
        {
            return angle switch
            {
                0 => "0",
                30 => "1/2",
                45 => "√2/2",
                60 => "√3/2",
                90 => "1",
                _ => "?"
            };
        }

        return angle switch
        {
            0 => "1",
            30 => "√3/2",
            45 => "√2/2",
            60 => "1/2",
            90 => "0",
            _ => "?"
        };
    }

    private Question GenerateAngle()
    {
        int[] angles = { 0, 30, 45, 60, 90, 120, 135, 150, 180 };
        int a = angles[_rnd.Next(angles.Length)];
        string correct = $"{a}°";

        var options = new List<string> { correct };
        while (options.Count < 4)
        {
            string fake = $"{angles[_rnd.Next(angles.Length)]}°";
            if (!options.Contains(fake))
                options.Add(fake);
        }

        options.Sort();
        int correctIndex = options.IndexOf(correct);

        return new Question
        {
            Text = "Какой угол соответствует точке на единичной окружности?",
            Options = options.ToArray(),
            CorrectIndex = correctIndex,
            Explanation = $"Правильный угол: {correct}"
        };
    }

    private Question GenerateIdentity()
    {
        var identities = new List<(string text, string correct, string[] fakes)>
        {
            ("sin²x + cos²x = ?", "1", new[] { "0", "2", "sin2x" }),
            ("sin(2x) = ?", "2sinx·cosx", new[] { "sinx+cosx", "cos²x−sin²x", "1" }),
            ("cos(2x) = ?", "cos²x−sin²x", new[] { "2sinx·cosx", "1", "sin²x−cos²x" }),
            ("tg(x) = ?", "sinx/cosx", new[] { "cosx/sinx", "1/sinx", "1/cosx" })
        };

        var item = identities[_rnd.Next(identities.Count)];
        var options = new List<string> { item.correct };
        options.AddRange(item.fakes);
        options.Sort();

        int correctIndex = options.IndexOf(item.correct);

        return new Question
        {
            Text = item.text,
            Options = options.ToArray(),
            CorrectIndex = correctIndex,
            Explanation = $"Правильно: {item.correct}"
        };
    }
}
