using Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLogic
{
    public class TestAvgScore
    {
        [Fact]
        public void TestName()
        {
            Module m = new Module() { Name = "Test", Coef = 2 };
            AvgScore avg = new AvgScore(m, 10);
            Assert.Equal("Test", avg.Element.Name);
            Assert.Equal(10, (double)avg.Average, 3);
        }
        [Fact]
        public void TestComputeUnit()
        {
            Module m1 = new Module() { Name = "Maths", Coef = 2 };
            Module m2 = new Module() { Name = "Physique", Coef = 3 };

            Unit u = new Unit() { Name = "Sciences", Coef = 1 };
            ModUnit mu1 = new ModUnit() { Module = m1, Unit = u };
            ModUnit mu2 = new ModUnit() { Module = m2, Unit = u };
            u.AddModUnit(mu1);
            u.AddModUnit(mu2);

            List<Exam> exams = new List<Exam>()
    {
        new Exam() { Module = m1, Score = 10, Coef = 1, IsAbsent = false },
        new Exam() { Module = m1, Score = 14, Coef = 2, IsAbsent = false },

        new Exam() { Module = m2, Score = 8, Coef = 1, IsAbsent = false },
        new Exam() { Module = m2, Score = 12, Coef = 3, IsAbsent = false }
    };

            AvgScore[] results = u.ComputeAverages(exams);

            Assert.Equal(2, results.Length);

            // Moyenne m1 = (10×1 + 14×2) / (1+2) = 12.67
            Assert.Equal(12.67, (double)results[0].Average, 2);
            Assert.Equal("Maths", results[0].Element.Name);

            // Moyenne m2 = (8×1 + 12×3) / (1+3) = 11
            Assert.Equal(11, (double)results[1].Average, 2);
            Assert.Equal("Physique", results[1].Element.Name);
        }
    }
}
