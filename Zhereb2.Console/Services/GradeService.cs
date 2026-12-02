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
            if (score >= 90)
                return "A";
            else if (score >= 80)
                return "B";
            else if (score >= 70)
                return "C";
            else if (score >= 60)
                return "D";
            else
                return "F";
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
