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

            if (!File.Exists(_filePath))
                return database;

            string[] lines = File.ReadAllLines(_filePath);

            foreach (string line in lines)
            {
                string cleanLine = line.Trim();

                if (cleanLine.Length == 0 || cleanLine.StartsWith("#"))
                    continue;

                string[] parts = cleanLine.Split('|');
                if (parts.Length < 3)
                    continue;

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

            return database;
        }
    }
}