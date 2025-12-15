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
            Wine wine = new Wine
            {
                Name = txtWineName.Text,
                Sort = txtWineSort.Text,
                VintageYear = int.Parse(txtWineYear.Text),
                Price = int.Parse(txtWinePrice.Text)
            };
            catalogService.AddWineIntoCatalog(wine, givenCatalog);
            Close();


        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            catalogName.Content = givenCatalog.Name;
        }
    }
}
