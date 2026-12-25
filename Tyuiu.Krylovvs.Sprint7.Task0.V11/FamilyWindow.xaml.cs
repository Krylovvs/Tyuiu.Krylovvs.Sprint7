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
    /// Логика взаимодействия для FamilyWindow.xaml
    /// </summary>
    public partial class FamilyWindow : Window
    {

        private readonly Employee _employee;
        private readonly List<FamilyMember> _allFamilyMembers;

        public FamilyWindow(Employee employee, List<FamilyMember> allFamilyMembers)
        {
            InitializeComponent();
            _employee = employee;
            _allFamilyMembers = allFamilyMembers;

            Title = $"Члены семьи — {_employee.FullName}";
            EmployeeHeaderText.Text = $"Состав семьи сотрудника: {_employee.FullName} ({_employee.Position})";
            LastNameBox.Text = _employee.LastName;
            BirthDatePicker.SelectedDate = new DateTime(2015, 1, 1);

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            FamilyGrid.ItemsSource = null;
            FamilyGrid.ItemsSource = _allFamilyMembers.Where(f => f.EmployeeId == _employee.Id).ToList();
        }

        private void AddMember_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameBox.Text) || string.IsNullOrWhiteSpace(FirstNameBox.Text))
            {
                MessageBox.Show("Укажите фамилию и имя члена семьи.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int nextId = _allFamilyMembers.Count > 0 ? _allFamilyMembers.Max(f => f.Id) + 1 : 1;
            string relation = (RelationCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Ребенок";

            _allFamilyMembers.Add(new FamilyMember
            {
                Id = nextId,
                EmployeeId = _employee.Id,
                LastName = LastNameBox.Text.Trim(),
                FirstName = FirstNameBox.Text.Trim(),
                MiddleName = MiddleNameBox.Text.Trim(),
                Relation = relation,
                BirthDate = BirthDatePicker.SelectedDate ?? DateTime.Today
            });

            FirstNameBox.Clear();
            MiddleNameBox.Clear();
            RefreshGrid();
        }

        private void DeleteMember_Click(object sender, RoutedEventArgs e)
        {
            if (FamilyGrid.SelectedItem is not FamilyMember selected)
            {
                MessageBox.Show("Выберите запись в таблице для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _allFamilyMembers.Remove(selected);
            RefreshGrid();
        }
    }
}
