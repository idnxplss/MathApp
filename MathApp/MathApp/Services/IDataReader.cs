using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathApp.Models;

namespace MathApp.Services
{
    internal class IDataReader
    {
        public interface IDataReader
        {
            Dictionary<string, List<QuestionGenerator>> ReadQuestions();
        }
    }
}
