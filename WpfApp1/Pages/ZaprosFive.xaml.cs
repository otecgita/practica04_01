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
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.AppData;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Логика взаимодействия для ZaprosFive.xaml
    /// </summary>
    public partial class ZaprosFive : Page
    {
        public ZaprosFive()
        {
            InitializeComponent();
            LoadDepartments();
        }
        private void LoadDepartments()
        {
            try
            {
                var departments = Connect.context.Otdel
                    .OrderBy(o => o.Nazvanie_otdela)
                    .ToList();

                DepartmentComboBox.ItemsSource = departments;
                DepartmentComboBox.SelectedIndex = departments.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отделов: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowButton_Click(object sender, RoutedEventArgs e)
        {
            if (DepartmentComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите отдел из списка", "Информация",
                              MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var selectedDepartment = (Otdel)DepartmentComboBox.SelectedItem;
            LoadMolCountByDepartment(selectedDepartment.ID_Otdela);
        }

        private void LoadMolCountByDepartment(int departmentId)
        {
            try
            {
                int molCount = (from mol in Connect.context.MOL
                                where mol.ID_Otdela == departmentId
                                select mol).Count();

                CountTextBlock.Text = molCount.ToString();

                var molList = from mol in Connect.context.MOL
                              where mol.ID_Otdela == departmentId
                              orderby mol.Familia, mol.Imya, mol.Otchestvo
                              select mol;

                MolDataGrid.ItemsSource = molList.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
        }
    }
}
