using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.Krylovvs.Sprint7.Task0.V11.Lib.Models
{
    public class CsvStorageService
    {
        private const string Sep = ";";

        public void SaveAll(string folderPath, IEnumerable<Department> depts, IEnumerable<Employee> emps, IEnumerable<FamilyMember> family)
        {
            Directory.CreateDirectory(folderPath);

            var deptLines = new List<string> { "Id;Name;StaffCount" };
            deptLines.AddRange(depts.Select(d => $"{d.Id};{Escape(d.Name)};{d.StaffCount}"));
            File.WriteAllLines(Path.Combine(folderPath, "departments.csv"), deptLines, Encoding.UTF8);

            var empLines = new List<string> { "Id;DepartmentId;LastName;FirstName;MiddleName;Address;Phone;BirthDate;Position;HireDate;ExperienceYears;Education;Salary" };
            empLines.AddRange(emps.Select(e => string.Join(Sep,
                e.Id, e.DepartmentId, Escape(e.LastName), Escape(e.FirstName), Escape(e.MiddleName),
                Escape(e.Address), Escape(e.Phone), e.BirthDate.ToString("yyyy-MM-dd"),
                Escape(e.Position), e.HireDate.ToString("yyyy-MM-dd"), e.ExperienceYears,
                Escape(e.Education), e.Salary.ToString(CultureInfo.InvariantCulture))));
            File.WriteAllLines(Path.Combine(folderPath, "employees.csv"), empLines, Encoding.UTF8);

            var famLines = new List<string> { "Id;EmployeeId;LastName;FirstName;MiddleName;Relation;BirthDate" };
            famLines.AddRange(family.Select(f => string.Join(Sep,
                f.Id, f.EmployeeId, Escape(f.LastName), Escape(f.FirstName),
                Escape(f.MiddleName), Escape(f.Relation), f.BirthDate.ToString("yyyy-MM-dd"))));
            File.WriteAllLines(Path.Combine(folderPath, "family.csv"), famLines, Encoding.UTF8);
        }

        public (List<Department> Depts, List<Employee> Emps, List<FamilyMember> Family) LoadAll(string folderPath)
        {
            var depts = new List<Department>();
            var emps = new List<Employee>();
            var family = new List<FamilyMember>();

            string deptPath = Path.Combine(folderPath, "departments.csv");
            if (File.Exists(deptPath))
            {
                foreach (var line in File.ReadAllLines(deptPath, Encoding.UTF8).Skip(1))
                {
                    var p = line.Split(Sep);
                    if (p.Length >= 3)
                        depts.Add(new Department { Id = int.Parse(p[0]), Name = p[1], StaffCount = int.Parse(p[2]) });
                }
            }

            string empPath = Path.Combine(folderPath, "employees.csv");
            if (File.Exists(empPath))
            {
                foreach (var line in File.ReadAllLines(empPath, Encoding.UTF8).Skip(1))
                {
                    var p = line.Split(Sep);
                    if (p.Length >= 13)
                    {
                        int deptId = int.Parse(p[1]);
                        emps.Add(new Employee
                        {
                            Id = int.Parse(p[0]),
                            DepartmentId = deptId,
                            DepartmentName = depts.FirstOrDefault(d => d.Id == deptId)?.Name ?? "Не указано",
                            LastName = p[2],
                            FirstName = p[3],
                            MiddleName = p[4],
                            Address = p[5],
                            Phone = p[6],
                            BirthDate = DateTime.Parse(p[7]),
                            Position = p[8],
                            HireDate = DateTime.Parse(p[9]),
                            ExperienceYears = int.Parse(p[10]),
                            Education = p[11],
                            Salary = decimal.Parse(p[12], CultureInfo.InvariantCulture)
                        });
                    }
                }
            }

            string famPath = Path.Combine(folderPath, "family.csv");
            if (File.Exists(famPath))
            {
                foreach (var line in File.ReadAllLines(famPath, Encoding.UTF8).Skip(1))
                {
                    var p = line.Split(Sep);
                    if (p.Length >= 7)
                    {
                        family.Add(new FamilyMember
                        {
                            Id = int.Parse(p[0]),
                            EmployeeId = int.Parse(p[1]),
                            LastName = p[2],
                            FirstName = p[3],
                            MiddleName = p[4],
                            Relation = p[5],
                            BirthDate = DateTime.Parse(p[6])
                        });
                    }
                }
            }

            return (depts, emps, family);
        }

        private static string Escape(string val) => val.Replace(";", ",");
    }
}
