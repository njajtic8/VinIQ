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
    /// Interaction logic for FrmWarehouse.xaml
    /// </summary>
    public partial class FrmWarehouse : Window
    {
        WarehouseService warehouseService = new WarehouseService();
        public FrmWarehouse()
        {
            InitializeComponent();
        }

        private void btnShowWarehouses_Click(object sender, RoutedEventArgs e)
        {
            var selectedWarehouse = dgWarehouses.SelectedItem as Warehouse;
            FrmWarehouseWines frmWarehouseWines = new FrmWarehouseWines(selectedWarehouse);
            Close();
            frmWarehouseWines.Show();

        }

     

        private void dgWarehouses_Load(object sender, RoutedEventArgs e)
        {

            loadData();
        }

        private void loadData()
        {
            dgWarehouses.ItemsSource = warehouseService.GetWarehouses();
            dgWarehouses.Columns[0].Visibility = Visibility.Hidden;
            dgWarehouses.Columns[3].Visibility = Visibility.Hidden;
            dgWarehouses.Columns[1].Header = "Naziv";
            dgWarehouses.Columns[2].Header = "Adresa";

        }
        private void btnDeleteWarehouse_Click(object sender, RoutedEventArgs e)
        {
            var selectedWarehouse = dgWarehouses.SelectedItem as Warehouse;
            if (selectedWarehouse != null)
            {
                warehouseService.RemoveWarehouse(selectedWarehouse);
                loadData();
            }
            else MessageBox.Show("Potrebno je odabrati skladište za brisanje", "Upozorenje");
        }

        private void btnAddWarehouse_Click(object sender, RoutedEventArgs e)
        {
            FrmAddWarehouse frm = new FrmAddWarehouse();
            frm.Show();
            Close();
            dgWarehouses.ItemsSource = warehouseService.GetWarehouses();

        }

        private void btnUpdateWarehouses_Click(object sender, RoutedEventArgs e)
        {

            var selected = dgWarehouses.SelectedItem as Warehouse;
            FrmUpdateWarehouse frm = new FrmUpdateWarehouse(selected);  
            frm.Show(); 
            Close();

        }
    }
}
