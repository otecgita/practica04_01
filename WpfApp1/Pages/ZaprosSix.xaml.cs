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
    /// Логика взаимодействия для ZaprosSix.xaml
    /// </summary>
    public partial class ZaprosSix : Page
    {
        public ZaprosSix()
        {
            InitializeComponent();
            LoadDefaultDates();
            LoadMolList();
        }

        private void LoadDefaultDates()
        {
            StartDatePicker.SelectedDate = DateTime.Today.AddMonths(-1);
            EndDatePicker.SelectedDate = DateTime.Today;
        }

        private void LoadMolList()
        {
            try
            {
                var molQuery = from mol in Connect.context.MOL
                               join otdel in Connect.context.Otdel on mol.ID_Otdela equals otdel.ID_Otdela
                               orderby mol.Familia, mol.Imya, mol.Otchestvo
                               select new
                               {
                                   mol.ID_MOL,
                                   mol.Familia,
                                   mol.Imya,
                                   mol.Otchestvo,
                                   otdel.Nazvanie_otdela
                               };

                var molList = molQuery.ToList();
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
                MessageBox.Show($"Ошибка при загрузке списка МОЛ: {ex.Message}\n\n" +
                              $"Проверьте:\n1. Подключение к базе данных\n" +
                              $"2. Наличие таблиц MOL и Otdel\n" +
                              $"3. Что поля Familia, Imya, Otchestvo не содержат NULL",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowButton_Click(object sender, RoutedEventArgs e)
        {
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите период", "Информация",
                              MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DateTime startDate = StartDatePicker.SelectedDate.Value;
            DateTime endDate = EndDatePicker.SelectedDate.Value;

            if (startDate > endDate)
            {
                MessageBox.Show("Дата начала периода не может быть больше даты окончания", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoadWrittenOffMaterials(startDate, endDate);
        }

        private void LoadWrittenOffMaterials(DateTime startDate, DateTime endDate)
        {
            try
            {
                IQueryable<Spisanie> baseQuery = Connect.context.Spisanie
                    .Where(s => s.Date_spisan >= startDate && s.Date_spisan <= endDate);

                if (FilterByMolCheckBox.IsChecked == true && MolComboBox.SelectedItem != null)
                {
                    dynamic selectedMol = MolComboBox.SelectedItem;
                    int molId = selectedMol.ID_MOL;

                    baseQuery = from s in baseQuery
                                join mc in Connect.context.Material_Cena on s.ID_MC equals mc.ID_MC
                                where mc.ID_MOL == molId
                                select s;
                }
                var query = from s in baseQuery
                            join mc in Connect.context.Material_Cena on s.ID_MC equals mc.ID_MC
                            join mol in Connect.context.MOL on mc.ID_MOL equals mol.ID_MOL
                            join otdel in Connect.context.Otdel on mol.ID_Otdela equals otdel.ID_Otdela
                            orderby s.Date_spisan descending
                            select new
                            {
                                mc.Nazvanie,
                                s.Nomer_akta,
                                s.Date_spisan,
                                mc.Cena,
                                mol.Familia,
                                mol.Imya,
                                mol.Otchestvo,
                                otdel.Nazvanie_otdela
                            };

                var result = query.AsEnumerable()
                                 .Select(x => new
                                 {
                                     x.Nazvanie,
                                     x.Nomer_akta,
                                     x.Date_spisan,
                                     x.Cena,
                                     MOL = $"{x.Familia} {x.Imya} {x.Otchestvo}",
                                     Otdel = x.Nazvanie_otdela
                                 })
                                 .ToList();

                MaterialsDataGrid.ItemsSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterByMolCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            MolComboBox.IsEnabled = true;
        }

        private void FilterByMolCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            MolComboBox.IsEnabled = false;
        }

        
            }
        }
