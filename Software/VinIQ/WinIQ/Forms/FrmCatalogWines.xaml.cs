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
        User loggedUser;
        public FrmCatalogWines(Catalog catalogID, User user)
        {
            InitializeComponent();
            catalog = catalogID;
            ShowButtons(user);

        }

        public void LoadCatalogWines()
        {
            var winesInCatalog = catalogService.GetAllWinesFromCatalog(catalog.Id_WineCatalog);
            dgCatalogWines.ItemsSource = winesInCatalog;
            
        }
        private void dgCatalogWines_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCatalogWines();
           

        }


        void deleteWine()
        {
            var selectedWine = dgCatalogWines.SelectedItem as Wine;
            if (selectedWine != null)
            {
                catalogService.RemoveWineFromCatalog(selectedWine, catalog);
                LoadCatalogWines();
            }
            else MessageBox.Show("Potrebno je odabrati vino", "Upozorenje");


        }
        private void btnDeleteWineFromCatalog_Click(object sender, RoutedEventArgs e)
        {
            deleteWine();   


        }


        private void btnDetalji_Click(object sender, RoutedEventArgs e)
        {
            var selectedWine = dgCatalogWines.SelectedItem as Wine;
            if (selectedWine != null)
            {
                FrmWineDetails frmWineDetails = new FrmWineDetails(selectedWine);
                Close();
                frmWineDetails.Show();

            }
            else MessageBox.Show("Potrebno je odabrati vino", "Upozorenje");
        
        }
        private void ShowButtons(User user)
        {
            if (user.Type == "kupac")
            {
                btnDeleteWineFromCatalog.Visibility = Visibility.Collapsed;
            }
        }


    }
}
