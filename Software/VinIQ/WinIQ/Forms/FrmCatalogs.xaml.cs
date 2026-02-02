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
        User loggedUser;
        public WineCatalogHome(User user)
        {
            InitializeComponent();
            loggedUser = user;
            ShowButtons(user);
        }
        void LoadCatalogs()

        {
            var allCatalogs = catalogService.GetCatalogs();
            dgCatalogs.ItemsSource = allCatalogs;
            dgCatalogs.Columns[0].Visibility = Visibility.Hidden;
            dgCatalogs.Columns[3].Visibility = Visibility.Hidden;
            dgCatalogs.Columns[1].Header = "Naziv";
            dgCatalogs.Columns[2].Header = "Opis";

        }

       

        void deleteCatalog()
        {

            var selectedCatalog = dgCatalogs.SelectedItem as Catalog;
            if(selectedCatalog != null) 
            catalogService.RemoveCatalog(selectedCatalog);

            else MessageBox.Show("Nije odabran niti jedan katalog!", "Upozorenje");


        }

       

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var selectedCatalog = getCatalog();
            if (selectedCatalog != null)
            {
                FrmCatalogAdd frmCatalogAdd = new FrmCatalogAdd(selectedCatalog);
                Close();
                frmCatalogAdd.Show();
            }
            else MessageBox.Show("Nije odabran niti jedan katalog!", "Upozorenje");

        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

     private Catalog getCatalog()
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
            Catalog newCatalog = getCatalog();
            if (newCatalog != null)
            {
                FrmCatalogWines frmCatalogWines = new FrmCatalogWines(newCatalog, loggedUser);
                Close();
                frmCatalogWines.ShowDialog();
            }
            else MessageBox.Show("Nije odabran niti jedan katalog!", "Upozorenje");
        }

        private void btnCreateNew_Click(object sender, RoutedEventArgs e)
        {
            FrmNewCatalog frmNewCatalog = new FrmNewCatalog();
            Close();    
            frmNewCatalog.ShowDialog();
            LoadCatalogs();

        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedCatalog = dgCatalogs.SelectedItem as Catalog;
            if (selectedCatalog != null)
            {
                FrmUpdateCatalogProp frmUpdateCatalogProp = new FrmUpdateCatalogProp(selectedCatalog, loggedUser);
                Close();
                frmUpdateCatalogProp.ShowDialog();
                LoadCatalogs();
            }
            else MessageBox.Show("Potrebno je odabrati katalog za uređivanje", "Upozorenje");
        }

        private void ShowButtons(User loggedUser)
        {
            if(loggedUser.Type == "kupac")
            {
                btnCreateNew.Visibility = Visibility.Collapsed;
                btnEdit.Visibility = Visibility.Collapsed;
                btnDelete.Visibility = Visibility.Collapsed;
                btnAdd.Visibility = Visibility.Collapsed;
            }
        }


       

        }
}
