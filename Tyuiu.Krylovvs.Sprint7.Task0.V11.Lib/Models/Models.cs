using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.Krylovvs.Sprint7.Task0.V11.Lib.Models
{
        public class Department
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public int StaffCount { get; set; } // Количество штатных единиц
        }

        public class Employee
        {
            public int Id { get; set; }
            public int DepartmentId { get; set; }
            public string DepartmentName { get; set; } = string.Empty; // Для отображения в таблице
            public string LastName { get; set; } = string.Empty;
            public string FirstName { get; set; } = string.Empty;
            public string MiddleName { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public DateTime BirthDate { get; set; } = new(1990, 1, 1);
            public string Position { get; set; } = string.Empty;
            public DateTime HireDate { get; set; } = DateTime.Today;
            public int ExperienceYears { get; set; }
            public string Education { get; set; } = "Высшее";
            public decimal Salary { get; set; }

            public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
        }

        public class FamilyMember
        {
            public int Id { get; set; }
            public int EmployeeId { get; set; }
            public string LastName { get; set; } = string.Empty;
            public string FirstName { get; set; } = string.Empty;
            public string MiddleName { get; set; } = string.Empty;
            public string Relation { get; set; } = "Ребенок"; // Супруг(а), Ребенок
            public DateTime BirthDate { get; set; } = new(2015, 1, 1);
        }

        public class DepartmentStats
        {
            public string DepartmentName { get; set; } = string.Empty;
            public int StaffUnits { get; set; }
            public int ActualEmployees { get; set; }
            public decimal MonthlyPayroll { get; set; } // ФОТ за месяц
            public decimal YearlyPayroll => MonthlyPayroll * 12; // ФОТ за год
        }

        public class GeneralStats
        {
            public int TotalEmployees { get; set; }
            public decimal TotalMonthlySalary { get; set; }
            public decimal AverageSalary { get; set; }
            public decimal MinSalary { get; set; }
            public decimal MaxSalary { get; set; }
            public double AverageExperience { get; set; }
        }
    }
