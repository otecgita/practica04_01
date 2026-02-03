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
    /// Логика взаимодействия для OtshetTri.xaml
    /// </summary>
    public partial class OtshetTri : Page
    {
        public OtshetTri()
        {
            InitializeComponent(); 
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Получаем данные с группировкой
                var query = from otdel in Connect.context.Otdel
                            join mol in Connect.context.MOL on otdel.ID_Otdela equals mol.ID_Otdela
                            join mc in Connect.context.Material_Cena on mol.ID_MOL equals mc.ID_MOL
                            orderby otdel.Nazvanie_otdela, mol.Familia, mc.Nazvanie
                            group new { mc, mol, otdel } by new { otdel.Nazvanie_otdela, mol } into g
                            select g;

                var flatList = new List<dynamic>();

                foreach (var group in query.ToList())
                {
                    // Добавляем заголовок отдела и ответственного
                    flatList.Add(new
                    {
                        Отдел = group.Key.Nazvanie_otdela,
                        Ответственный = $"{group.Key.mol.Familia} {group.Key.mol.Imya} {group.Key.mol.Otchestvo}",
                        Наименование = "",
                        Стоимость = "",
                        ДатаВвода = "",
                        IsHeader = true
                    });

                    // Добавляем материалы
                    foreach (var item in group)
                    {
                        flatList.Add(new
                        {
                            Отдел = "",
                            Ответственный = "",
                            Наименование = item.mc.Nazvanie,
                            Стоимость = item.mc.Cena.ToString("N2") + " руб.",
                            ДатаВвода = item.mc.Data_Vvoda.ToString("dd.MM.yyyy"),
                            IsHeader = false
                        });
                    }

                    // Добавляем итоговую строку
                    flatList.Add(new
                    {
                        Отдел = "",
                        Ответственный = "Итого:",
                        Наименование = "",
                        Стоимость = group.Sum(x => x.mc.Cena).ToString("N2") + " руб.",
                        ДатаВвода = "",
                        IsTotal = true
                    });
                }

                ReportDataGrid.ItemsSource = flatList;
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
