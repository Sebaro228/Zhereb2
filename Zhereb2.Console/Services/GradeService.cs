using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Console.Services
{
    public class GradeService
    {
        public string GetLetterGrade(double score)
        {
            if (score == 85) return "B";
            throw new NotImplementedException();
        }
        public double GetGPA(List<double> scores)
        {
            throw new NotImplementedException();
        }
        public bool IsPassing(double score)
        {
            throw new NotImplementedException();
        }
        public string GetGradeDescription(string letterGrade)
        {
            throw new NotImplementedException();
        }
        public bool IsExcellent(double score)
        {
            throw new NotImplementedException();
        }
    }
}
