using Microsoft.EntityFrameworkCore.Metadata.Internal;
using pr23102_Homyakov_3.Entity;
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
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr23102_Homyakov_3
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private readonly Entities1 context;

        public MainWindow()
        {
            InitializeComponent();
            context = new Entities1();
            LoadAllDisciplines();
        }

        private void LoadAllDisciplines()
        {
            try
            {
                var disciplines = context.Discipline
                    .OrderBy(d => d.Title)
                    .ToList();

                LoadData.ItemsSource = disciplines;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string searchText = tbFind.Text?.Trim();

                var query = context.Discipline.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query = query.Where(d => d.Title.Contains(searchText));
                }

                var selectedSort = (cbSort.SelectedItem as ComboBoxItem)?.Content.ToString();

                if (selectedSort == "По возрастанию")
                {
                    query = query.OrderBy(d => d.Title);
                }
                else
                {
                    query = query.OrderByDescending(d => d.Title);
                }

                var result = query.ToList();

                if (result.Count == 0)
                {
                    MessageBox.Show("Результаты поиска отсутствуют", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                LoadData.ItemsSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении поиска: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
    }
}
