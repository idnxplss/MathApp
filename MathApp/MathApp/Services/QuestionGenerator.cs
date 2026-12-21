using MathApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace MathApp.Services
{
    public class QuestionGenerator
    {
        private Random _rnd;
        private Dictionary<string, List<Question>> _database;

        public QuestionGenerator()
        {
            _rnd = new Random();
            _database = new Dictionary<string, List<Question>>();
            LoadDatabase();
        }

        private void LoadDatabase()
        {
            string filePath = Directory.GetCurrentDirectory() + "\\questions.txt";

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл questions.txt не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string[] lines = File.ReadAllLines(filePath);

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
                string imagePath = parts.Length >= 4 ? parts[3].Trim() : "";

                if (!_database.ContainsKey(topic))
                    _database[topic] = new List<Question>();

                _database[topic].Add(new Question { Text = text, Answer = answer, ImagePath = imagePath });
            }
        }

        public List<string> GetTopics()
        {
            return _database.Keys.ToList();
        }

        public List<Question> Generate(List<string> types, int count)
        {
            var pool = new List<Question>();

            foreach (var type in types)
            {
                if (_database.ContainsKey(type))
                    pool.AddRange(_database[type]);
            }

            if (pool.Count == 0)
            {
                foreach (var list in _database.Values)
                    pool.AddRange(list);
            }

            return pool.OrderBy(x => _rnd.Next()).Take(Math.Min(count, pool.Count)).ToList();
        }
    }
}