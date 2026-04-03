using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using EmployeeWebApplication.Models;

namespace EmployeeWebApplication.Utilities
{
    public class CsvParser
    {
        // Requirement: DateTo can be NULL, equivalent to today
        private const string NullValue = "NULL";

        // Requirement: More than one date format to be supported
        // These are the most common international and regional formats
        private readonly string[] _supportedFormats =
        {
            "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy",
            "yyyy/MM/dd", "dd.MM.yyyy", "d.M.yyyy",
            "yyyy-M-d", "M/d/yyyy"
        };

        /// <summary>
        /// Asynchronously streams the CSV file line-by-line using IAsyncEnumerable.
        /// This approach is highly memory-efficient as it doesn't load the whole file into RAM.
        /// </summary>
        public async IAsyncEnumerable<EmployeeRecord> ParseAsync(Stream stream)
        {
            using var reader = new StreamReader(stream);

            // Read the first line to check for a header
            string line = await reader.ReadLineAsync();
            if (line == null) yield break;

            // Smart Header Detection: If the first line doesn't start with a number, it's a header
            if (char.IsDigit(line.Trim()[0]))
            {
                var record = ParseLine(line);
                if (record != null) yield return record;
            }

            // Process the rest of the file line by line
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var record = ParseLine(line);
                if (record != null)
                {
                    // yield return allows the caller to start processing data 
                    // while we are still reading the next lines
                    yield return record;
                }
            }
        }

        private EmployeeRecord ParseLine(string line)
        {
            try
            {
                // Split by comma and clean up whitespace
                var parts = line.Split(',').Select(p => p.Trim()).ToArray();

                // Ensure we have exactly 4 columns as per assignment
                if (parts.Length != 4) return null;

                return new EmployeeRecord
                {
                    EmpID = int.Parse(parts[0]),
                    ProjectID = int.Parse(parts[1]),
                    DateFrom = SmartParseDate(parts[2]),
                    DateTo = IsNull(parts[3]) ? DateTime.Today : SmartParseDate(parts[3])
                };
            }
            catch
            {
                // In a real-world app, we can log the specific line that failed
                return null;
            }
        }

        private bool IsNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ||
                   value.Equals(NullValue, StringComparison.OrdinalIgnoreCase);
        }

        private DateTime SmartParseDate(string value)
        {
            // 1. Try standard .NET parsing (respects server culture)
            if (DateTime.TryParse(value, out var result))
                return result;

            // 2. Supports "all" common formats)
            // CultureInfo.InvariantCulture ensures it works the same on any OS/Region
            if (DateTime.TryParseExact(value, _supportedFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var exactResult))
            {
                return exactResult;
            }

            // Fallback: If parsing fails entirely, default to Today to keep the app running
            return DateTime.Today;
        }
    }
}