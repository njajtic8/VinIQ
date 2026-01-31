using BusinessLogicLayer;
using DataAccesLayer;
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
    /// Interaction logic for FrmCatalogWines.xaml
    /// </summary>
    public partial class FrmCatalogWines : Window
    {
        CatalogService catalogService = new CatalogService();
        Catalog catalog;
        public FrmCatalogWines(Catalog catalogID)
        {
            InitializeComponent();
            catalog = catalogID;

        }

        public void LoadCatalogWines()
        {
            var winesInCatalog = catalogService.GetAllWinesFromCatalog(catalog.Id_WineCatalog);
            dgCatalogWines.ItemsSource = winesInCatalog;
            dgCatalogWines.Columns[0].Visibility = Visibility.Hidden;
            dgCatalogWines.Columns[5].Visibility = Visibility.Hidden;
            dgCatalogWines.Columns[6].Visibility = Visibility.Hidden;
            dgCatalogWines.Columns[7].Visibility = Visibility.Hidden;
            dgCatalogWines.Columns[1].Header = "Ime";
            dgCatalogWines.Columns[2].Header = "Vrsta";
            dgCatalogWines.Columns[3].Header = "Godina proizvodnje";
            dgCatalogWines.Columns[4].Header = "Cijena(€)";

        }
        private void dgCatalogWines_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCatalogWines();
           

        }


        void deleteWine()
        {
            var selectedWine = dgCatalogWines.SelectedItem as Wine;
            catalogService.RemoveWineFromCatalog(selectedWine, catalog);
            LoadCatalogWines();
            
        }
        private void btnDeleteWineFromCatalog_Click(object sender, RoutedEventArgs e)
        {
            deleteWine();   


        }

        private void btnAzuriraj_Click(object sender, RoutedEventArgs e)
        {
            var wine = dgCatalogWines.SelectedItem as Wine;
            FrmUpdateWine frmUpdateWine = new FrmUpdateWine(wine, false);
            Close();
            frmUpdateWine.ShowDialog();
            LoadCatalogWines() ;
            
   
        }
    }
}
