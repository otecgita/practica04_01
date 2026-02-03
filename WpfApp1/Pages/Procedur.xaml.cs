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
    /// Логика взаимодействия для Procedur.xaml
    /// </summary>
    public partial class Procedur : Page
    {
        public Procedur()
        {
            InitializeComponent();  
            LoadMolList();
        }

        private void LoadMolList()
        {
            try
            {
                var molList = Connect.context.MOL
                    .OrderBy(m => m.Familia)
                    .ThenBy(m => m.Imya)
                    .ThenBy(m => m.Otchestvo)
                    .Select(m => new
                    {
                        m.ID_MOL,
                        FullName = m.Familia + " " + m.Imya + " " + m.Otchestvo
                    })
                    .ToList();

                MolComboBox.ItemsSource = molList;
                MolComboBox.SelectionChanged += MolComboBox_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке списка МОЛ: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MolComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MolComboBox.SelectedItem != null)
            {
                dynamic selectedMol = MolComboBox.SelectedItem;
                int molId = selectedMol.ID_MOL;
                LoadMaterialsWithDepreciation(molId);
            }
        }

        private void LoadMaterialsWithDepreciation(int molId)
        {
            try
            {
                var materials = Connect.context.GetMaterialBaluesWithDepreciation(molId).ToList();
                MC.ItemsSource = materials;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}