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
        int catalog;
        public FrmCatalogWines(int catalogID)
        {
            InitializeComponent();
            catalog = catalogID;

        }

        private void dgCatalogWines_Loaded(object sender, RoutedEventArgs e)
        {
            var winesInCatalog = catalogService.GetAllWinesFromCatalog(catalog);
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
    }
}
