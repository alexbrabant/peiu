using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Logic
{
    [DataContract]
    public class Unit : EducationalElement
    {
        [DataMember] private List<ModUnit> modUnits = new List<ModUnit>();
        public ModUnit[] ListModUnits()
        {
            return modUnits.ToArray();
        }
        public void AddModUnit(ModUnit r)
        {
            modUnits.Add(r);
        }
        public void RemoveModUnit(ModUnit r)
        {
            modUnits.Remove(r);
        }
        public AvgScore[] ComputeAverages(IEnumerable<Exam> exams)
        {
            List<AvgScore> avgScores = new List<AvgScore>();
            foreach (var modUnit in modUnits)
            {
                var module = modUnit.Module;
                if (module != null)
                {
                    AvgScore moduleAvg = module.ComputeAverage(exams);
                    if (moduleAvg != null)
                    {
                        avgScores.Add(moduleAvg);
                    }
                }
            }

            return avgScores.ToArray();
        }


    }
}
