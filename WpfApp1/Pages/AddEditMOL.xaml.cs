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
    /// Логика взаимодействия для AddEditMOL.xaml
    /// </summary>
    public partial class AddEditMOL : Page
    {
        MOL mol;
        bool check;
        public AddEditMOL(MOL c)
        {
            InitializeComponent();
            if (c == null)
            {
                mol = new MOL();
                check = true;
            }
            else
            {
                mol = c;
                check = false;

            }
            DataContext = mol;
            CB.ItemsSource = Connect.context.Otdel.ToList();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (check)
            {
                Connect.context.MOL.Add(mol);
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
