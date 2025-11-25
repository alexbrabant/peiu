using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class AvgScore
    {
        private float average;
        private EducationalElement element;

        public EducationalElement Element { get => element; }
        public float Average { get => average; }

        public AvgScore(EducationalElement elem, float avg)
        {
            element = elem;
            average = avg;
        }


        public override string ToString()
        {
            return element.Name + " : " + average.ToString("0.00");
        }
    }
}
