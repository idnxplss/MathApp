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
        private IDataReader _reader;

        
        public QuestionGenerator(IDataReader reader)
        {
            _rnd = new Random();
            _reader = reader;
            _database = _reader.ReadQuestions();
        }

        public List<string> GetTopics()
        {
            return _database.Keys.ToList();
        }

        public List<Question> Generate(List<string> types, int count)
        {
            List<Question> pool = new List<Question>();

            foreach (string type in types)
            {
                if (_database.ContainsKey(type))
                {
                    pool.AddRange(_database[type]);
                }
            }

            if (pool.Count < count)
                throw new InvalidDataException(
                    $"В выбранных темах доступно заданий: {pool.Count}, требуется: {count}.\n" +
                    "Откройте настройки и выберите больше тем или меньше заданий. Можно также добавить задания в questions.txt. После добавления, перезапустите программу");

            return pool.OrderBy(x => _rnd.Next()).Take(count).ToList();
        }
    }
}