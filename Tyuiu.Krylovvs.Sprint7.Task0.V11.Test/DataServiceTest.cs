using Tyuiu.Krylovvs.Sprint7.Task0.V11.Lib.Models;

namespace Tyuiu.Krylovvs.Sprint7.Task0.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CalculateGeneralStats_ReturnsCorrectMinMaxAvgSum()
        {
            var service = new HrAnalyticsService();
            var employees = new List<Employee>
        {
            new() { Salary = 50000, ExperienceYears = 2 },
            new() { Salary = 100000, ExperienceYears = 6 },
            new() { Salary = 150000, ExperienceYears = 10 }
        };

            var stats = service.CalculateGeneralStats(employees);

            Assert.AreEqual(3, stats.TotalEmployees);
            Assert.AreEqual(300000m, stats.TotalMonthlySalary);
            Assert.AreEqual(100000m, stats.AverageSalary);
            Assert.AreEqual(50000m, stats.MinSalary);
            Assert.AreEqual(150000m, stats.MaxSalary);
            Assert.AreEqual(6.0, stats.AverageExperience);
        }

        [TestMethod]
        public void CalculateDepartmentStats_ComputesMonthlyAndYearlyPayroll()
        {
            var service = new HrAnalyticsService();
            var depts = new List<Department> { new() { Id = 1, Name = "ИТ-отдел", StaffCount = 5 } };
            var emps = new List<Employee>
        {
            new() { DepartmentId = 1, Salary = 120000 },
            new() { DepartmentId = 1, Salary = 80000 }
        };

            var result = service.CalculateDepartmentStats(depts, emps);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(200000m, result[0].MonthlyPayroll);
            Assert.AreEqual(2400000m, result[0].YearlyPayroll);
            Assert.AreEqual(2, result[0].ActualEmployees);
        }

        [TestMethod]
        public void CsvStorageService_SaveAndLoad_PreservesAllData()
        {
            var storage = new CsvStorageService();
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

            var depts = new List<Department> { new() { Id = 1, Name = "Бухгалтерия", StaffCount = 3 } };
            var emps = new List<Employee>
        {
            new()
            {
                Id = 10, DepartmentId = 1, LastName = "Иванова", FirstName = "Анна", MiddleName = "Петровна",
                Position = "Главный бухгалтер", Salary = 95000m, ExperienceYears = 12, Education = "Высшее"
            }
        };
            var family = new List<FamilyMember>
        {
            new() { Id = 1, EmployeeId = 10, LastName = "Иванов", FirstName = "Максим", Relation = "Ребенок" }
        };

            storage.SaveAll(tempDir, depts, emps, family);
            var loaded = storage.LoadAll(tempDir);

            Assert.AreEqual(1, loaded.Depts.Count);
            Assert.AreEqual("Иванова", loaded.Emps[0].LastName);
            Assert.AreEqual(95000m, loaded.Emps[0].Salary);
            Assert.AreEqual(1, loaded.Family.Count);

            Directory.Delete(tempDir, true);
        }
    }
}
