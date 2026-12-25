using Microsoft.Win32;
using System.Text;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Tyuiu.Krylovvs.Sprint7.Task0.V11.Lib.Models;

namespace Tyuiu.Krylovvs.Sprint7.Task0.V11
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private readonly CsvStorageService _storage = new();
        private readonly HrAnalyticsService _analytics = new();

        private List<Department> _departments = new();
        private List<Employee> _employees = new();
        private List<FamilyMember> _familyMembers = new();

        private string _currentDataFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        
        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            // Если данных ещё нет — создаём демо-набор и сохраняем в CSV
            if (!File.Exists(System.IO.Path.Combine(_currentDataFolder, "employees.csv")))
            {
                //SeedDemoData();
                _storage.SaveAll(_currentDataFolder, _departments, _employees, _familyMembers);
            }
            else
            {
                (_departments, _employees, _familyMembers) = _storage.LoadAll(_currentDataFolder);
            }

            RefreshDepartmentCombos();
            ApplyFiltersAndRefreshGrid();
        }

        private void SeedDemoData()
        {
            _departments = new List<Department>
        {
            new() { Id = 1, Name = "ИТ-отдел", StaffCount = 5 },
            new() { Id = 2, Name = "Бухгалтерия", StaffCount = 3 },
            new() { Id = 3, Name = "Отдел продаж", StaffCount = 6 }
        };

            _employees = new List<Employee>
        {
            new()
            {
                Id = 1, DepartmentId = 1, DepartmentName = "ИТ-отдел",
                LastName = "Смирнов", FirstName = "Алексей", MiddleName = "Игоревич",
                Address = "г. Тюмень, ул. Республики, д. 45, кв. 12", Phone = "+7 (912) 345-67-89",
                BirthDate = new DateTime(1992, 5, 14), Position = "Ведущий разработчик",
                HireDate = new DateTime(2020, 3, 10), ExperienceYears = 8,
                Education = "Высшее", Salary = 145000m
            },
            new()
            {
                Id = 2, DepartmentId = 2, DepartmentName = "Бухгалтерия",
                LastName = "Козлова", FirstName = "Елена", MiddleName = "Викторовна",
                Address = "г. Тюмень, ул. Ленина, д. 18, кв. 4", Phone = "+7 (922) 111-22-33",
                BirthDate = new DateTime(1985, 11, 2), Position = "Главный бухгалтер",
                HireDate = new DateTime(2017, 9, 1), ExperienceYears = 15,
                Education = "Высшее", Salary = 110000m
            },
            new()
            {
                Id = 3, DepartmentId = 3, DepartmentName = "Отдел продаж",
                LastName = "Волков", FirstName = "Дмитрий", MiddleName = "Сергеевич",
                Address = "г. Тюмень, ул. Мельникайте, д. 102, кв. 88", Phone = "+7 (904) 555-66-77",
                BirthDate = new DateTime(1998, 2, 20), Position = "Менеджер по работе с клиентами",
                HireDate = new DateTime(2023, 6, 15), ExperienceYears = 3,
                Education = "Среднее специальное", Salary = 75000m
            }
        };

            _familyMembers = new List<FamilyMember>
        {
            new() { Id = 1, EmployeeId = 1, LastName = "Смирнова", FirstName = "Ольга", MiddleName = "Андреевна", Relation = "Супруг(а)", BirthDate = new DateTime(1994, 8, 12) },
            new() { Id = 2, EmployeeId = 1, LastName = "Смирнов", FirstName = "Артём", MiddleName = "Алексеевич", Relation = "Ребенок", BirthDate = new DateTime(2021, 4, 3) },
            new() { Id = 3, EmployeeId = 2, LastName = "Козлова", FirstName = "Мария", MiddleName = "Дмитриевна", Relation = "Ребенок", BirthDate = new DateTime(2014, 10, 19) }
        };
        }

        private void RefreshDepartmentCombos()
        {
            var filterList = new List<Department> { new() { Id = 0, Name = "Все подразделения" } };
            filterList.AddRange(_departments);

            DeptFilterCombo.ItemsSource = filterList;
            DeptFilterCombo.SelectedIndex = 0;

            EditDeptCombo.ItemsSource = _departments;
        }

        private void ApplyFiltersAndRefreshGrid()
        {
            if (EmployeesGrid == null || SearchBox == null || DeptFilterCombo == null || EduFilterCombo == null)
                return;

            int? selectedDeptId = (DeptFilterCombo.SelectedItem as Department)?.Id;
            string? selectedEdu = (EduFilterCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();

            var filtered = _analytics.SearchAndFilter(_employees, SearchBox.Text, selectedDeptId, selectedEdu).ToList();

            EmployeesGrid.ItemsSource = null;
            EmployeesGrid.ItemsSource = filtered;

            UpdateStatusBar(filtered);
        }

        private void UpdateStatusBar(IEnumerable<Employee> currentList)
        {
            var stats = _analytics.CalculateGeneralStats(currentList);
            StatsTextBlock.Text =
                $"Сотрудников: {stats.TotalEmployees} | " +
                $"ФОТ (мес): {stats.TotalMonthlySalary:N2} ₽ | " +
                $"Средний оклад: {stats.AverageSalary:N2} ₽ | " +
                $"Мин: {stats.MinSalary:N2} ₽ | " +
                $"Макс: {stats.MaxSalary:N2} ₽ | " +
                $"Средний стаж: {stats.AverageExperience} г.";
        }

        // --- События фильтрации и выбора ---

        private void FilterChanged(object sender, EventArgs e) => ApplyFiltersAndRefreshGrid();

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Clear();
            DeptFilterCombo.SelectedIndex = 0;
            EduFilterCombo.SelectedIndex = 0;
            ApplyFiltersAndRefreshGrid();
        }

        private void EmployeesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EditPanel.DataContext = EmployeesGrid.SelectedItem as Employee;
        }

        // --- CRUD-операции с сотрудниками ---

        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            int nextId = _employees.Count > 0 ? _employees.Max(x => x.Id) + 1 : 1;
            var defaultDept = _departments.FirstOrDefault();

            var newEmp = new Employee
            {
                Id = nextId,
                DepartmentId = defaultDept?.Id ?? 0,
                DepartmentName = defaultDept?.Name ?? "Не указано",
                LastName = "Новый",
                FirstName = "Сотрудник",
                Position = "Специалист",
                Salary = 60000m,
                HireDate = DateTime.Today,
                BirthDate = new DateTime(1995, 1, 1)
            };

            _employees.Add(newEmp);
            ApplyFiltersAndRefreshGrid();
            EmployeesGrid.SelectedItem = newEmp;
        }

        private void DeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeesGrid.SelectedItem is not Employee selected)
            {
                MessageBox.Show("Выберите сотрудника в таблице для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirm = MessageBox.Show($"Удалить карточку сотрудника {selected.FullName}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm == MessageBoxResult.Yes)
            {
                _employees.Remove(selected);
                _familyMembers.RemoveAll(f => f.EmployeeId == selected.Id);
                EditPanel.DataContext = null;
                ApplyFiltersAndRefreshGrid();
            }
        }

        private void ApplyEdit_Click(object sender, RoutedEventArgs e)
        {
            if (EditPanel.DataContext is not Employee edited)
            {
                MessageBox.Show("Сначала выберите сотрудника в таблице.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(edited.LastName) || string.IsNullOrWhiteSpace(edited.FirstName))
            {
                MessageBox.Show("Фамилия и имя обязательны для заполнения.", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (edited.Salary < 0 || edited.ExperienceYears < 0)
            {
                MessageBox.Show("Оклад и стаж не могут быть отрицательными.", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Синхронизируем название подразделения после смены DepartmentId в ComboBox
            edited.DepartmentName = _departments.FirstOrDefault(d => d.Id == edited.DepartmentId)?.Name ?? "Не указано";

            ApplyFiltersAndRefreshGrid();
            MessageBox.Show("Данные сотрудника обновлены. Не забудьте сохранить изменения в CSV.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // --- Работа с CSV-файлами ---

        private void LoadCsv_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Выберите папку с CSV-файлами (departments.csv, employees.csv, family.csv)",
                InitialDirectory = _currentDataFolder
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _currentDataFolder = dialog.FolderName;
                    (_departments, _employees, _familyMembers) = _storage.LoadAll(_currentDataFolder);
                    RefreshDepartmentCombos();
                    ApplyFiltersAndRefreshGrid();
                    MessageBox.Show("Данные успешно загружены из CSV.", "Загрузка", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при чтении CSV: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveCsv_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Выберите папку для сохранения CSV-файлов",
                InitialDirectory = _currentDataFolder
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _currentDataFolder = dialog.FolderName;
                    _storage.SaveAll(_currentDataFolder, _departments, _employees, _familyMembers);
                    MessageBox.Show($"Файлы сохранены в папку:\n{_currentDataFolder}", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении CSV: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // --- Открытие дочерних окон ---

        private void OpenFamilyWindow_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeesGrid.SelectedItem is not Employee selected)
            {
                MessageBox.Show("Выберите сотрудника, чтобы просмотреть или изменить состав его семьи.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var win = new FamilyWindow(selected, _familyMembers) { Owner = this };
            win.ShowDialog();
        }

        private void OpenDepartmentsWindow_Click(object sender, RoutedEventArgs e)
        {
            var win = new DepartmentsWindow(_departments, _employees) { Owner = this };
            win.ShowDialog();

            // Обновляем названия подразделений у сотрудников и списки после закрытия окна
            foreach (var emp in _employees)
                emp.DepartmentName = _departments.FirstOrDefault(d => d.Id == emp.DepartmentId)?.Name ?? "Не указано";

            RefreshDepartmentCombos();
            ApplyFiltersAndRefreshGrid();
        }

        private void OpenChartWindow_Click(object sender, RoutedEventArgs e)
        {
            var deptStats = _analytics.CalculateDepartmentStats(_departments, _employees);
            var win = new ChartWindow(deptStats) { Owner = this };
            win.ShowDialog();
        }

        private void OpenHelp_Click(object sender, RoutedEventArgs e)
        {
            var win = new HelpWindow { Owner = this };
            win.ShowDialog();
        }

        private void OpenAbout_Click(object sender, RoutedEventArgs e)
        {
            var win = new AboutWindow { Owner = this };
            win.ShowDialog();
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();
    }
}