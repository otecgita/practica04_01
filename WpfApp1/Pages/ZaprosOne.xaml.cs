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
    /// Логика взаимодействия для ZaprosOne.xaml
    /// </summary>
    public partial class ZaprosOne : Page
    {
        public ZaprosOne()
        {
            InitializeComponent();
            

        }
        private void LoadData()
        {
            try
            {
                var query = from mc in Connect.context.Material_Cena
                            join a in Connect.context.Amortizacia on mc.ID_MC equals a.ID_MC into amortGroup
                            from amort in amortGroup.DefaultIfEmpty()
                            select new
                            {
                                mc.ID_MC,
                                mc.Nazvanie,
                                mc.Cena,
                                mc.Data_Vvoda,
                                Data_amort = amort != null ? amort.Data_amort : (DateTime?)null,
                                Proc_stavka = amort != null ? amort.Proc_stavka : 0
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
                        SummaAmort = x.Proc_stavka != 0 ? x.Cena * (x.Proc_stavka / 100) : 0,
                        OstatStoimost = x.Proc_stavka != 0 ? x.Cena - (x.Cena * (x.Proc_stavka / 100)) : x.Cena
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

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}

