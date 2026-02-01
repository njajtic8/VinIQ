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
    /// Interaction logic for FrmAddNewWineIntoWarehouse.xaml
    /// </summary>
    public partial class FrmAddNewWineIntoWarehouse : Window
    {
        WineService wineService = new WineService();
        WarehouseService warehouseService = new WarehouseService();
        Warehouse selectedWarehouse = new Warehouse();
        User selectedUser;
        public FrmAddNewWineIntoWarehouse(Warehouse warehouse, User user)
        {
            InitializeComponent();
            cmbWines.ItemsSource = wineService.GetWines();
            selectedWarehouse = warehouse;
            selectedUser = user;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
              var selectedWine = cmbWines.SelectedItem as Wine;
            int quantity = int.Parse(txtPrice.Text);
            if (selectedWine != null && quantity != 0)
            {
                warehouseService.AddNewWineIntoWarehouse(selectedWarehouse, selectedWine, quantity);
                Close();
                FrmWarehouseWines frm = new FrmWarehouseWines(selectedWarehouse, selectedUser);
                frm.ShowDialog();
            }
            else MessageBox.Show("Potrebno je odabrati vino te količina ne smije biti manja od 1");
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
