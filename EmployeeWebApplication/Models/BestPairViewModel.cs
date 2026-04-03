using System.Collections.Generic;

namespace EmployeeWebApplication.Models
{
    /// <summary>
    /// Represents the data transfer object used to display the final result in the UI.
    /// </summary>
    public class BestPairViewModel
    {
        // The ID of the first employee in the pair
        public int EmployeeId1 { get; set; }

        // The ID of the second employee in the pair
        public int EmployeeId2 { get; set; }

        // List of specific projects where these two employees overlapped
        public List<ProjectOverlap> ProjectDetails { get; set; } = new List<ProjectOverlap>();

        // Total sum of overlap days across all shared projects
        public int TotalOverlapDays { get; set; }

        /// <summary>
        /// Formats the result according to the sample output requirement (e.g., 143, 218, 8).
        /// </summary>
        public string Summary => $"{EmployeeId1}, {EmployeeId2}, {TotalOverlapDays}";
    }
}