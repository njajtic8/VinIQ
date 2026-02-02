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
    /// Interaction logic for FrmCatalogAdd.xaml
    /// </summary>
    public partial class FrmCatalogAdd : Window
    {
        CatalogService catalogService = new CatalogService();
        Catalog givenCatalog;
        WineService wineService = new WineService();
        
        public FrmCatalogAdd(Catalog catalog)
        {
            InitializeComponent();
            givenCatalog = catalog;

        }

        private void txtWineName_Copy_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void btnSaveWine_Click(object sender, RoutedEventArgs e)
        {
             if ((txtWineName.Text.Trim() != string.Empty || txtWinePrice.Text.Trim() != string.Empty || txtWineYear.Text.Trim() != string.Empty || txtWineSort.Text.Trim() != string.Empty)
                && cmbVino.SelectedItem != null)
            {
                MessageBox.Show("Možeš ili upisati novo vino ili odabrati postojeće, ne oboje!");
                return;
            }

             if (txtWineName.Text != string.Empty  && txtWinePrice.Text.Trim() != string.Empty && txtWineYear.Text.Trim() != string.Empty && txtWineSort.Text.Trim() != string.Empty)
            {
                Wine wine = new Wine
                {
                    Name = txtWineName.Text,
                    Sort = txtWineSort.Text,
                    VintageYear = int.Parse(txtWineYear.Text),
                    Price = int.Parse(txtWinePrice.Text)
                };

                catalogService.AddWineIntoCatalog(wine, givenCatalog);
                Close();
                return;
            }

            
            if (cmbVino.SelectedItem != null)
            {
                var selectedWine = cmbVino.SelectedItem as Wine;
                try
                {
                    catalogService.AddWineIntoCatalog(selectedWine, givenCatalog);
                    Close();
                    return;
                }
                catch (System.InvalidOperationException)
                {
                    MessageBox.Show("Ovo vino već postoji u katalogu", "Upozorenje");
                }
            }

            MessageBox.Show("Molimo unesite vino ili odaberite postojeće.");
        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            catalogName.Content = "Dodaj vino u " + givenCatalog.Name;
            var wines = wineService.GetWines();
            var wineNames = wineService.GetWines();
            cmbVino.ItemsSource = wineNames;
        }

        private void cmbVino_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
          

        }
    }
}
