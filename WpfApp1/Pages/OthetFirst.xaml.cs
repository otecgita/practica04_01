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
    /// Логика взаимодействия для OthetFirst.xaml
    /// </summary>
    public partial class OthetFirst : Page
    {
        public OthetFirst()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                var query = from mol in Connect.context.MOL
                            join otdel in Connect.context.Otdel on mol.ID_Otdela equals otdel.ID_Otdela
                            orderby mol.Familia, mol.Imya, mol.Otchestvo
                            select new
                            {
                                Фамилия = mol.Familia,
                                Имя = mol.Imya,
                                Отчество = mol.Otchestvo,
                                Должность = mol.Dolgnost,
                                Отдел = otdel.Nazvanie_otdela
                            };

                var result = query.ToList();

                // Создаем список с нумерацией
                var numberedResult = new List<dynamic>();
                for (int i = 0; i < result.Count; i++)
                {
                    numberedResult.Add(new
                    {
                        Номер = i + 1,
                        result[i].Фамилия,
                        result[i].Имя,
                        result[i].Отчество,
                        result[i].Должность,
                        result[i].Отдел
                    });
                }

                ReportDataGrid.ItemsSource = numberedResult;
                TotalTextBlock.Text = $"Всего записей: {result.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}

