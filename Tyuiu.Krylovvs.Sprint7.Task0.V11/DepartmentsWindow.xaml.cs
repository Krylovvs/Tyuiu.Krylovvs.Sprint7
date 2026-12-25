using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Tyuiu.Krylovvs.Sprint7.Task0.V11.Lib.Models;

namespace Tyuiu.Krylovvs.Sprint7.Task0.V11
{
    /// <summary>
    /// Логика взаимодействия для DepartmentsWindow.xaml
    /// </summary>
    public partial class DepartmentsWindow : Window
    {
        private readonly List<Department> _departments;
        private readonly List<Employee> _employees;

        public DepartmentsWindow(List<Department> departments, List<Employee> employees)
        {
            InitializeComponent();
            _departments = departments;
            _employees = employees;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            DepartmentsGrid.ItemsSource = null;
            DepartmentsGrid.ItemsSource = _departments;
        }

        private void AddDept_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DeptNameBox.Text))
            {
                MessageBox.Show("Введите наименование подразделения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(StaffCountBox.Text, out int staffCount) || staffCount < 0)
            {
                MessageBox.Show("Количество штатных единиц должно быть целым неотрицательным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int nextId = _departments.Count > 0 ? _departments.Max(d => d.Id) + 1 : 1;
            _departments.Add(new Department
            {
                Id = nextId,
                Name = DeptNameBox.Text.Trim(),
                StaffCount = staffCount
            });

            DeptNameBox.Clear();
            StaffCountBox.Text = "1";
            RefreshGrid();
        }

        private void DeleteDept_Click(object sender, RoutedEventArgs e)
        {
            if (DepartmentsGrid.SelectedItem is not Department selected)
            {
                MessageBox.Show("Выберите подразделение в таблице.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (_employees.Any(emp => emp.DepartmentId == selected.Id))
            {
                MessageBox.Show("Нельзя удалить подразделение, в котором числятся сотрудники.", "Запрет удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _departments.Remove(selected);
            RefreshGrid();
        }
    }
}
