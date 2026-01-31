using BusinessLogicLayer;
using DataAccesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

        Catalog selectedCatalog = new Catalog();
        void LoadCatalogs()

        {
            var allCatalogs = catalogService.GetCatalogs();
            dgCatalogs.ItemsSource = allCatalogs;
            dgCatalogs.Columns[0].Visibility = Visibility.Hidden;
            dgCatalogs.Columns[3].Visibility = Visibility.Hidden;
            dgCatalogs.Columns[1].Header = "Naziv";
            dgCatalogs.Columns[2].Header = "Opis";

        }

        public Catalog ReturnSelectedCatalog()
        {
            var selectedCatalog = dgCatalogs.SelectedItem as Catalog;
            if (selectedCatalog != null)
                return selectedCatalog;
            
            else return null;
        }

        void deleteCatalog()
        {

            var selectedCatalog = dgCatalogs.SelectedItem as Catalog;
            if(selectedCatalog != null) 
            catalogService.RemoveCatalog(selectedCatalog);
            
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
            var selectedCatalog = ReturnSelectedCatalog();
            FrmCatalogAdd frmCatalogAdd = new FrmCatalogAdd(selectedCatalog);
            Close();
            frmCatalogAdd.Show();
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

     private Catalog getCatalogId()
        {
            var selectedCatalog = dgCatalogs.SelectedItem as Catalog;
            return selectedCatalog;

        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            deleteCatalog();
            LoadCatalogs();
        }
       
       
        private void dgCatalog_Load(object sender, RoutedEventArgs e)
        {
           LoadCatalogs();
         }

        private void btnShow_Click(object sender, RoutedEventArgs e)
        {
            Catalog newCatalog = getCatalogId();
            FrmCatalogWines frmCatalogWines = new FrmCatalogWines(newCatalog);
            Close();
            frmCatalogWines.ShowDialog();
        }
    }
}
