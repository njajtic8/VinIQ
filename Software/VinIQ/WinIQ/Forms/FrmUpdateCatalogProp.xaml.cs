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
    /// Interaction logic for FrmUpdateCatalogProp.xaml
    /// </summary>
    public partial class FrmUpdateCatalogProp : Window
    {
        Catalog selectedCatalog;
        User loggedUser;
         public FrmUpdateCatalogProp(Catalog catalog, User user)
        {
             InitializeComponent();
            loggedUser = user;
            txtName.Text = catalog.Name;
            txtDescription.Text = catalog.Description;
            selectedCatalog = catalog;
            
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            CatalogService catalogService = new CatalogService();
            Catalog catalog = new Catalog
            {
                Id_WineCatalog = selectedCatalog.Id_WineCatalog,
                Name = txtName.Text,
                Description = txtDescription.Text
                
            };


            if(txtDescription.Text != "" && txtDescription.Text.Length<=20 && txtName.Text != "")
            catalogService.UpdateCatalog(catalog);
            WineCatalogHome wineCatalogHome = new WineCatalogHome(loggedUser);
            Close();
            wineCatalogHome.Show();


        }
    }
}
