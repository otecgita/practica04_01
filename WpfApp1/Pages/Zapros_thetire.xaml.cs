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
    /// Логика взаимодействия для Zapros_thetire.xaml
    /// </summary>
    public partial class Zapros_thetire : Page
    {
        public Zapros_thetire()
        {
            InitializeComponent();
            LoadMolList();
        }
            private void LoadMolList()
            {
            try
            {
                var molList = (from mol in Connect.context.MOL
                               join otdel in Connect.context.Otdel on mol.ID_Otdela equals otdel.ID_Otdela
                               orderby mol.Familia, mol.Imya, mol.Otchestvo
                               select new
                               {
                                   mol.ID_MOL,
                                   mol.Familia,
                                   mol.Imya,
                                   mol.Otchestvo,
                                   otdel.Nazvanie_otdela
                               }).ToList();

                var formattedMolList = molList.Select(m => new
                {
                    m.ID_MOL,
                    FullName = $"{m.Familia} {m.Imya} {m.Otchestvo} ({m.Nazvanie_otdela})",
                    m.Familia,
                    m.Imya,
                    m.Otchestvo
                }).ToList();

                MolComboBox.ItemsSource = formattedMolList;
                MolComboBox.SelectedIndex = formattedMolList.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке списка МОЛ: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowButton_Click(object sender, RoutedEventArgs e)
            {
                if (MolComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите МОЛ из списка", "Информация",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                dynamic selectedMol = MolComboBox.SelectedItem;
                int molId = selectedMol.ID_MOL;
                LoadWrittenOffMaterials(molId);
            }

            private void LoadWrittenOffMaterials(int molId)
            {
            try
            {
                var query = from s in Connect.context.Spisanie
                            join mc in Connect.context.Material_Cena on s.ID_MC equals mc.ID_MC
                            where mc.ID_MOL == molId
                            orderby s.Date_spisan descending
                            select new
                            {
                                mc.Nazvanie,
                                mc.Cena,
                                mc.Data_Vvoda,  
                                s.Date_spisan,
                                s.Nomer_akta
                            };
                var result = query.AsEnumerable()
                                 .Select(x => new
                                 {
                                     x.Nazvanie,
                                     x.Cena,
                                     x.Data_Vvoda,
                                     x.Date_spisan,
                                     x.Nomer_akta,
                                     UsagePeriodDays = (x.Date_spisan - x.Data_Vvoda).TotalDays.ToString("N0")
                                 })
                                 .ToList();

                MaterialsDataGrid.ItemsSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке списанных материалов: {ex.Message}", "Ошибка",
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

