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

            if (pool.Count == 0)
            {
                foreach (List<Question> list in _database.Values)
                {
                    pool.AddRange(list);
                }
            }

            return pool.OrderBy(x => _rnd.Next()).Take(Math.Min(count, pool.Count)).ToList();
        }
    }
}