using System.Collections.Generic;
using System.Linq;

namespace EmployeeWebApplication.Models
{
    public class LongestOverlapResult
    {
        public int EmpID1 { get; set; }
        public int EmpID2 { get; set; }

        public List<ProjectOverlap> CommonProjects { get; set; } = new List<ProjectOverlap>();

        public int TotalDays => CommonProjects.Sum(p => p.Days);
    }
}
