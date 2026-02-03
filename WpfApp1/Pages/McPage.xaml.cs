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
    /// Логика взаимодействия для McPage.xaml
    /// </summary>
    public partial class McPage : Page
    {
        public McPage()
        {
            InitializeComponent();
            MC.ItemsSource = Connect.context.Material_Cena.ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditMc(null));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            MC.ItemsSource = Connect.context.Material_Cena.ToList();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditMc((sender as Button).DataContext as Material_Cena));
        }
    }
}
