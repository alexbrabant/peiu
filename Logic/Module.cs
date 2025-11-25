using System.Collections.Generic;
using System.Linq;

namespace Logic
{
    public class Module : EducationalElement
    {
        public override string ToString()
        {
            return Name;
        }
        public AvgScore ComputeAverage(IEnumerable<Exam> exams)
        {
            AvgScore avg = null;
            var moduleExams = exams.Where(e => e.Module.Equals(this) && !e.IsAbsent).ToList();
            if (moduleExams.Count > 0)
            {
                float totalScore = 0;
                float totalCoef = 0;
                foreach (var exam in moduleExams)
                {
                    totalScore += exam.Score * exam.Coef;
                    totalCoef += exam.Coef;
                }
                float average = totalScore / totalCoef;
                avg = new AvgScore(this, average);
            }
            return avg;

        }


    }
}