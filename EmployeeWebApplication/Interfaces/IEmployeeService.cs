using EmployeeWebApplication.Models;
using System.Collections.Generic;

namespace EmployeeWebApplication
{
    public interface IEmployeeService
    {
        LongestOverlapResult FindLongestWorkingPair(List<EmployeeRecord> records);
    }
}
