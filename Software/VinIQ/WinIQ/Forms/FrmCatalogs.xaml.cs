using BusinessLogicLayer;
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
using System.Windows.Shapes;

namespace WinIQ.Forms
{
    /// <summary>
    /// Interaction logic for WineCatalogHome.xaml
    /// </summary>
    public partial class WineCatalogHome : Window
    {
        private CatalogService catalogService = new CatalogService();

        void LoadCatalogs()

        {
            var allCatalogs = catalogService.GetCatalogs();
            dgCatalogs.ItemsSource = allCatalogs;
            dgCatalogs.Columns[0].Visibility = Visibility.Hidden;
            dgCatalogs.Columns[3].Visibility = Visibility.Hidden;
            dgCatalogs.Columns[1].Header = "Naziv";
            dgCatalogs.Columns[2].Header = "Opis";

        }

        public WineCatalogHome()
        {
            InitializeComponent();
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {

        }

     

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {

        }
       
       
        private void dgCatalog_Load(object sender, RoutedEventArgs e)
        {
           LoadCatalogs();
         }


    }
}
