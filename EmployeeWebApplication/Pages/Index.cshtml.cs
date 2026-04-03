using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EmployeeWebApplication.Models;
using EmployeeWebApplication.Utilities;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System;

namespace EmployeeWebApplication.Pages
{
    public class IndexModel : PageModel
    {
        private readonly CsvParser csvParser;
        private readonly IEmployeeService employeeService;

        public IndexModel(CsvParser csvParser, IEmployeeService employeeService)
        {
            this.csvParser = csvParser;
            this.employeeService = employeeService;
        }

        [BindProperty]
        public BestPairViewModel Result { get; set; }

        public void OnGet()
        {
            // Initializes the page on the first load
        }

        public async Task<IActionResult> OnPostAsync(IFormFile csvFile)
        {
            Result = null;

            if (!ValidateUploadedFile(csvFile))
                return Page();

            try
            {
                var records = await GetEmployeeRecordsAsync(csvFile);

                if (!records.Any())
                {
                    ModelState.AddModelError("csvFile", "The file is empty or the format is invalid.");
                    return Page();
                }

                var overlapResult = employeeService.FindLongestWorkingPair(records);

                if (overlapResult != null)
                {
                    Result = MapToViewModel(overlapResult);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "No overlapping work periods were found.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Processing error: {ex.Message}");
            }

            return Page();
        }

        private bool ValidateUploadedFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("csvFile", "Please upload a valid CSV file.");
                return false;
            }
            return true;
        }

        private async Task<List<EmployeeRecord>> GetEmployeeRecordsAsync(IFormFile file)
        {
            var records = new List<EmployeeRecord>();
            using var stream = file.OpenReadStream();

            await foreach (var record in csvParser.ParseAsync(stream))
            {
                records.Add(record);
            }
            return records;
        }

        private BestPairViewModel MapToViewModel(LongestOverlapResult result)
        {
            var consolidatedProjects = result.CommonProjects
                .GroupBy(p => p.ProjectID)
                .Select(g => new ProjectOverlap
                {
                    ProjectID = g.Key,
                    Days = g.Sum(x => x.Days)
                })
                .OrderByDescending(p => p.Days)
                .ToList();

            return new BestPairViewModel
            {
                EmployeeId1 = result.EmpID1,
                EmployeeId2 = result.EmpID2,
                ProjectDetails = consolidatedProjects,
                TotalOverlapDays = consolidatedProjects.Sum(p => p.Days)
            };
        }
    }
}