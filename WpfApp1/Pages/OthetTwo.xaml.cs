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
    /// Логика взаимодействия для OthetTwo.xaml
    /// </summary>
    public partial class OthetTwo : Page
    {
        public OthetTwo()
        {
            InitializeComponent(); LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Сначала получаем данные без форматирования
                var query = from s in Connect.context.Spisanie
                            join mc in Connect.context.Material_Cena on s.ID_MC equals mc.ID_MC
                            join mol in Connect.context.MOL on mc.ID_MOL equals mol.ID_MOL
                            join otdel in Connect.context.Otdel on mol.ID_Otdela equals otdel.ID_Otdela
                            orderby s.Date_spisan descending
                            select new
                            {
                                mc.Nazvanie,
                                s.Date_spisan,
                                s.Nomer_akta,
                                mc.Cena,
                                mol.Familia,
                                mol.Imya,
                                otdel.Nazvanie_otdela
                            };

                var result = query.ToList();
                var totalAmount = result.Sum(r => r.Cena);

                // Форматируем данные уже в памяти
                var formattedResult = result.Select((r, index) => new
                {
                    Номер = index + 1,
                    Наименование = r.Nazvanie,
                    ДатаСписания = r.Date_spisan.ToString("dd.MM.yyyy"), // Теперь безопасно
                    НомерАкта = r.Nomer_akta,
                    Стоимость = r.Cena.ToString("N2") + " руб.",
                    Ответственный = $"{r.Familia} {r.Imya.Substring(0, 1)}.",
                    Отдел = r.Nazvanie_otdela
                }).ToList();

                ReportDataGrid.ItemsSource = formattedResult;
                TotalTextBlock.Text = $"{totalAmount:N2} руб.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV файл (*.csv)|*.csv",
                FileName = $"Списанные материалы_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    var items = ReportDataGrid.ItemsSource as System.Collections.IEnumerable;
                    using (var writer = new StreamWriter(saveFileDialog.FileName))
                    {
                        writer.WriteLine("№;Наименование;Дата списания;Номер акта;Стоимость;Ответственный;Отдел");

                        foreach (dynamic item in items)
                        {
                            writer.WriteLine(
                                $"{item.Номер};{item.Наименование};{item.ДатаСписания};" +
                                $"{item.НомерАкта};{item.Стоимость};{item.Ответственный};{item.Отдел}");
                        }
                    }

                    MessageBox.Show("Данные успешно экспортированы!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}
