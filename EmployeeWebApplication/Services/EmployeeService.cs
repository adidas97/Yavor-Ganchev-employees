using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeWebApplication.Models;

namespace EmployeeWebApplication.Services
{
    public class EmployeeService : IEmployeeService
    {
        public LongestOverlapResult FindLongestWorkingPair(List<EmployeeRecord> records)
        {
            if (records == null || records.Count == 0) return null;

            List<TempOverlap> allOverlaps = GetAllOverlaps(records);

            if (allOverlaps.Count == 0) return null;

            var bestPair = allOverlaps
                .GroupBy(o => new { o.Emp1, o.Emp2 }) 
                .OrderByDescending(g => g.Sum(x => x.Days)) 
                .First(); 

            return new LongestOverlapResult
            {
                EmpID1 = bestPair.Key.Emp1,
                EmpID2 = bestPair.Key.Emp2,
                CommonProjects = bestPair.Select(x => new ProjectOverlap
                {
                    ProjectID = x.ProjectId,
                    Days = x.Days
                }).ToList()
            };
        }

        private List<TempOverlap> GetAllOverlaps(List<EmployeeRecord> records)
        {
            var overlaps = new List<TempOverlap>();
            var groups = records.GroupBy(r => r.ProjectID);

            foreach (var projectGroup in groups)
            {
                var projectOverlaps = GetOverlapsForProject(projectGroup.ToList());
                overlaps.AddRange(projectOverlaps);
            }

            return overlaps;
        }

        private List<TempOverlap> GetOverlapsForProject(List<EmployeeRecord> emps)
        {
            var projectOverlaps = new List<TempOverlap>();

            for (int i = 0; i < emps.Count; i++)
            {
                for (int j = i + 1; j < emps.Count; j++)
                {
                    var overlap = CreateOverlapIfValid(emps[i], emps[j]);
                    if (overlap != null)
                    {
                        projectOverlaps.Add(overlap);
                    }
                }
            }

            return projectOverlaps;
        }

        private TempOverlap CreateOverlapIfValid(EmployeeRecord e1, EmployeeRecord e2)
        {
            if (e1.EmpID == e2.EmpID) return null;

            int days = CalculateOverlapDays(e1, e2);

            if (days <= 0) return null;

            return new TempOverlap
            {
                Emp1 = Math.Min(e1.EmpID, e2.EmpID),
                Emp2 = Math.Max(e1.EmpID, e2.EmpID),
                ProjectId = e1.ProjectID,
                Days = days
            };
        }

        private int CalculateOverlapDays(EmployeeRecord e1, EmployeeRecord e2)
        {
            DateTime start = e1.DateFrom > e2.DateFrom ? e1.DateFrom : e2.DateFrom;
            DateTime end = e1.DateTo < e2.DateTo ? e1.DateTo : e2.DateTo;

            return start < end ? (end - start).Days : 0;
        }
    }
}