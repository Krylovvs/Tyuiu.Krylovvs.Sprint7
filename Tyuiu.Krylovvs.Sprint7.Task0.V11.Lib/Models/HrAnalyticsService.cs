using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.Krylovvs.Sprint7.Task0.V11.Lib.Models
{
    public class HrAnalyticsService
    {
        public GeneralStats CalculateGeneralStats(IEnumerable<Employee> employees)
        {
            var list = employees.ToList();
            if (list.Count == 0)
                return new GeneralStats();

            return new GeneralStats
            {
                TotalEmployees = list.Count,
                TotalMonthlySalary = list.Sum(e => e.Salary),
                AverageSalary = Math.Round(list.Average(e => e.Salary), 2),
                MinSalary = list.Min(e => e.Salary),
                MaxSalary = list.Max(e => e.Salary),
                AverageExperience = Math.Round(list.Average(e => e.ExperienceYears), 1)
            };
        }

        public List<DepartmentStats> CalculateDepartmentStats(IEnumerable<Department> departments, IEnumerable<Employee> employees)
        {
            var empList = employees.ToList();
            return departments.Select(d =>
            {
                var deptEmps = empList.Where(e => e.DepartmentId == d.Id).ToList();
                return new DepartmentStats
                {
                    DepartmentName = d.Name,
                    StaffUnits = d.StaffCount,
                    ActualEmployees = deptEmps.Count,
                    MonthlyPayroll = deptEmps.Sum(e => e.Salary)
                };
            }).ToList();
        }

        public IEnumerable<Employee> SearchAndFilter(
            IEnumerable<Employee> source,
            string? searchText,
            int? departmentId,
            string? education)
        {
            var query = source;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(e =>
                    e.FullName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    e.Position.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    e.Phone.Contains(searchText, StringComparison.OrdinalIgnoreCase));
            }

            if (departmentId.HasValue && departmentId.Value > 0)
                query = query.Where(e => e.DepartmentId == departmentId.Value);

            if (!string.IsNullOrWhiteSpace(education) && education != "Все")
                query = query.Where(e => e.Education.Equals(education, StringComparison.OrdinalIgnoreCase));

            return query;
        }
    }
}
