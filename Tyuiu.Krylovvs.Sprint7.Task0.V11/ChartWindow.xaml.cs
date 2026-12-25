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
    /// Логика взаимодействия для ChartWindow.xaml
    /// </summary>
    public partial class ChartWindow : Window
    {
        public ChartWindow()
        {
            InitializeComponent();
        }

        private readonly List<DepartmentStats> _stats;

        public ChartWindow(List<DepartmentStats> stats)
        {
            InitializeComponent();
            _stats = stats;
            DeptStatsGrid.ItemsSource = _stats;
        }

        private void ChartCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => DrawHistogram();

        private void DrawHistogram()
        {
            ChartCanvas.Children.Clear();
            if (_stats.Count == 0 || ChartCanvas.ActualWidth <= 50 || ChartCanvas.ActualHeight <= 50)
                return;

            double maxVal = (double)_stats.Max(s => s.MonthlyPayroll);
            if (maxVal <= 0) maxVal = 1;

            double margin = 40;
            double usableWidth = ChartCanvas.ActualWidth - margin * 2;
            double usableHeight = ChartCanvas.ActualHeight - margin * 2;
            double barWidth = Math.Min(80, usableWidth / _stats.Count * 0.6);
            double step = usableWidth / _stats.Count;

            for (int i = 0; i < _stats.Count; i++)
            {
                double val = (double)_stats[i].MonthlyPayroll;
                double barHeight = (val / maxVal) * usableHeight;
                double x = margin + i * step + (step - barWidth) / 2;
                double y = margin + (usableHeight - barHeight);

                var rect = new Rectangle
                {
                    Width = barWidth,
                    Height = barHeight,
                    Fill = new SolidColorBrush(Color.FromRgb(43, 87, 154))
                };
                Canvas.SetLeft(rect, x);
                Canvas.SetTop(rect, y);
                ChartCanvas.Children.Add(rect);

                var valLabel = new TextBlock { Text = $"{val:N0} ₽", FontSize = 11, FontWeight = FontWeights.Bold };
                Canvas.SetLeft(valLabel, x);
                Canvas.SetTop(valLabel, y - 18);
                ChartCanvas.Children.Add(valLabel);

                var nameLabel = new TextBlock { Text = _stats[i].DepartmentName, FontSize = 11 };
                Canvas.SetLeft(nameLabel, x);
                Canvas.SetTop(nameLabel, margin + usableHeight + 5);
                ChartCanvas.Children.Add(nameLabel);
            }
        }
    }
}
