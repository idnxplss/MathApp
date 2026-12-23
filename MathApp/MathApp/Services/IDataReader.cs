using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathApp.Models;

namespace MathApp.Services
{

    public interface IDataReader
    {
        Dictionary<string, List<Question>> ReadQuestions();
    }
}
