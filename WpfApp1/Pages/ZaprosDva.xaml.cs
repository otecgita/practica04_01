using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для ZaprosDva.xaml
    /// </summary>
    public partial class ZaprosDva : Page
    {
        public ZaprosDva()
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
                               where mol.Familia != null && mol.Imya != null && mol.Otchestvo != null
                               orderby mol.Familia, mol.Imya, mol.Otchestvo
                               select new
                               {
                                   mol.ID_MOL,
                                   mol.Familia,
                                   mol.Imya,
                                   mol.Otchestvo,
                                   OtdelName = otdel.Nazvanie_otdela
                               }).ToList();

                var molListWithFullName = molList.Select(m => new
                {
                    m.ID_MOL,
                    FullName = $"{m.Familia} {m.Imya} {m.Otchestvo} ({m.OtdelName})",
                    m.Familia,
                    m.Imya,
                    m.Otchestvo,
                    m.OtdelName
                }).ToList();

                if (molListWithFullName.Count == 0)
                {
                    MessageBox.Show("В базе данных не найдено ни одного материально-ответственного лица.",
                                  "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                MolComboBox.ItemsSource = molListWithFullName;
                MolComboBox.SelectedIndex = molListWithFullName.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке списка МОЛ: {ex.Message}\n\nПроверьте:\n1. Подключение к базе данных\n2. Наличие таблиц MOL и Otdel\n3. Что поля Familia, Imya, Otchestvo не содержат NULL",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData(int molId)
        {
            try
            {
                // Сначала выполняем простой запрос к БД
                var query = from mc in Connect.context.Material_Cena
                            where mc.ID_MOL == molId
                            join mol in Connect.context.MOL on mc.ID_MOL equals mol.ID_MOL
                            join a in Connect.context.Amortizacia on mc.ID_MC equals a.ID_MC into amortGroup
                            from amort in amortGroup.DefaultIfEmpty()
                            select new
                            {
                                mc.ID_MC,
                                mc.Nazvanie,
                                mc.Cena,
                                mc.Data_Vvoda,
                                Data_amort = amort != null ? amort.Data_amort : (DateTime?)null,
                                Proc_stavka = amort != null ? amort.Proc_stavka : 0,
                                mol.Familia,
                                mol.Imya,
                                mol.Otchestvo
                            };
                var result = query.AsEnumerable()
                    .Select(x => new
                    {
                        x.ID_MC,
                        x.Nazvanie,
                        x.Cena,
                        x.Data_Vvoda,
                        x.Data_amort,
                        x.Proc_stavka,
                        MOL = $"{x.Familia} {x.Imya} {x.Otchestvo}", 
                        SummaAmort = x.Proc_stavka != 0 ? x.Cena * (x.Proc_stavka / 100m) : 0m,
                        OstatStoimost = x.Proc_stavka != 0 ? x.Cena - (x.Cena * (x.Proc_stavka / 100m)) : x.Cena
                    })
                    .ToList();

                MaterialValuesGrid.ItemsSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MolComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MolComboBox.SelectedItem != null)
            {
                dynamic selectedMol = MolComboBox.SelectedItem;
                int molId = selectedMol.ID_MOL;
                LoadData(molId);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (MolComboBox.SelectedItem != null)
            {
                dynamic selectedMol = MolComboBox.SelectedItem;
                int molId = selectedMol.ID_MOL;
                LoadData(molId);
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}
