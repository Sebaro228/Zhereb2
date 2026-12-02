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
            return scores?.Average() ?? 0;
        }
        public bool IsPassing(double score)
        {
            return score >= 60;
        }
        public string GetGradeDescription(string letterGrade)
        {
            switch (letterGrade.ToUpper())
            {
                case "A":
                    return "Excellent";
                case "B":
                    return "Good";
                case "C":
                    return "Average";
                case "D":
                    return "Below Average";
                case "F":
                    return "Failing";
                default:
                    return "Invalid Grade";
            }
        }
        public bool IsExcellent(double score)
        {
            throw new NotImplementedException();
        }
    }
}
