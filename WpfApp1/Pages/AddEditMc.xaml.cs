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
    /// Логика взаимодействия для AddEditMc.xaml
    /// </summary>
    public partial class AddEditMc : Page
    {
        Material_Cena material_Cena;
        bool check;
        public AddEditMc(Material_Cena c)
        {
            InitializeComponent();
            if (c == null)
            {
                material_Cena = new Material_Cena() { Data_Vvoda = DateTime.Now };
                check = true;
            }
            else
            {
                material_Cena = c;
                check = false;

            }
            DataContext = material_Cena;
            CB.ItemsSource = Connect.context.MOL.ToList();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (check)
            {
                Connect.context.Material_Cena.Add(material_Cena);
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
