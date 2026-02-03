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
    /// Логика взаимодействия для AddEditSpis.xaml
    /// </summary>
    public partial class AddEditSpis : Page
    {

        Spisanie spisanie;
        bool check;

        public AddEditSpis(Spisanie c)
        {
            InitializeComponent();
            if (c == null)
            {
                spisanie = new Spisanie() { Date_spisan = DateTime.Now };
                check = true;
            }
            else
            {
                spisanie = c;
                check = false;

            }
            DataContext = spisanie;
            CB.ItemsSource = Connect.context.Material_Cena.ToList();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (check)
            {
                Connect.context.Spisanie.Add(spisanie);
            }
            try
            {
                Connect.context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            Nav.MainFrame.GoBack();
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}
