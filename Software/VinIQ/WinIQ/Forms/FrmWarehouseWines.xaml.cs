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
    /// Interaction logic for FrmWarehouseWines.xaml
    /// </summary>
    public partial class FrmWarehouseWines : Window
    {
        Warehouse selectedWarehouse;
        WarehouseService warehouseService = new WarehouseService();
        public FrmWarehouseWines(Warehouse warehouse)
        {
            InitializeComponent();
            selectedWarehouse = warehouse;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            lblWarehouseName.Content = selectedWarehouse.Name;
            dgWarehouseWines.ItemsSource = warehouseService.GetWinesInWarehouse(selectedWarehouse);
            dgWarehouseWines.Columns[2].Header = "Vino";
            dgWarehouseWines.Columns[3].Header = "Količina";
            dgWarehouseWines.Columns[0].Visibility = Visibility.Hidden;
            dgWarehouseWines.Columns[1].Visibility = Visibility.Hidden; 
            dgWarehouseWines.Columns[4].Visibility = Visibility.Hidden;

        }

        private void btnUpdateQuantity_Click(object sender, RoutedEventArgs e)
        {
            var selectedWarehouseItem = dgWarehouseWines.SelectedItem as WarehouseItem;
            FrmUpdateWineQuantity frmUpdateWineQuantity = new FrmUpdateWineQuantity(selectedWarehouseItem);
            frmUpdateWineQuantity.Show();
            Close();
            
        }
    }
}
