using System.Collections.Generic;
using System.IO;
using MathApp.Models;

namespace MathApp.Services
{
    public class FileDataReader : IDataReader
    {
        private readonly string _filePath;

        public FileDataReader(string filePath)
        {
            _filePath = filePath;
        }

        public Dictionary<string, List<Question>> ReadQuestions()
        {
            Dictionary<string, List<Question>> database = new Dictionary<string, List<Question>>();

            string[] lines;
            try
            {
                lines = File.ReadAllLines(_filePath, new System.Text.UTF8Encoding(false, true));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.DecoderFallbackException)
            {
                string reason = ex switch
                {
                    FileNotFoundException or DirectoryNotFoundException =>
                        "Файл не найден. Восстановите questions.txt в папке приложения.",
                    System.Text.DecoderFallbackException =>
                        "Ошибка кодировки. Восстановите базу или сохраните её в UTF-8.",
                    _ => "Не удалось прочитать файл. Закройте программы, блокирующие его, и проверьте права на чтение."
                };
                throw new InvalidDataException($"{reason}\n{_filePath}", ex);
            }

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                string cleanLine = line.Trim();

                if (cleanLine.Length == 0 || cleanLine.StartsWith("#"))
                    continue;

                string[] parts = cleanLine.Split('|');
                if (parts.Length is < 3 or > 4 || parts.Take(3).Any(string.IsNullOrWhiteSpace)
                    || line.Contains('\0') || line.Contains('\uFFFD'))
                    throw new InvalidDataException(
                        $"Ошибка в questions.txt, строка {i + 1}.\nИсправьте запись по образцу: Тема|Вопрос|Ответ. " +
                        "Все три поля обязательны. Для задания с рисунком добавьте четвёртое поле, например |Images/circle1.png.");

                string topic = parts[0].Trim();
                string text = parts[1].Trim();
                string answer = parts[2].Trim();

                string imagePath = "";
                if (parts.Length >= 4)
                    imagePath = parts[3].Trim();

                if (!database.ContainsKey(topic))
                    database[topic] = new List<Question>();

                Question q = new Question();
                q.Text = text;
                q.Answer = answer;
                q.ImagePath = imagePath;

                database[topic].Add(q);
            }

            if (database.Count == 0)
                throw new InvalidDataException("В questions.txt нет заданий. Добавьте строки вида Тема|Вопрос|Ответ. Строки с # в начале считаются комментариями.");

            return database;
        }
    }
}