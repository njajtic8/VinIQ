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
    /// Interaction logic for FrmNewCatalog.xaml
    /// </summary>
    public partial class FrmNewCatalog : Window
    {
        public FrmNewCatalog()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            CatalogService catalogService = new CatalogService();
            Catalog catalog = new Catalog
            {
                Name = txtName.Text,
                Description = txtDescription.Text
            };

            if (catalog.Description.Length <= 20 && catalog.Name.Trim() != "")
            {
                catalogService.AddCatalog(catalog);
                Close();
            }
            else MessageBox.Show("Potrebno je upisati sve podatke te opis ne smije biti duži od 20 znakova");

        }
    }
}
