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
    /// Interaction logic for FrmUpdateWineQuantity.xaml
    /// </summary>
    public partial class FrmUpdateWineQuantity : Window
    {
        WarehouseItem selectedWarehouseItem;
        WarehouseService warehouseService = new WarehouseService();
        User selectedUser;
        public FrmUpdateWineQuantity(WarehouseItem warehouseItem, User user)
        {

            InitializeComponent();
            selectedWarehouseItem = warehouseItem;
            selectedUser = user;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            lblWineName.Content="VinIQ - " + selectedWarehouseItem.Wine.Name;
            txtWineQuantity.Text = selectedWarehouseItem.Quantity.ToString();
        }

        private void btnUpdateWineQuantity_Click(object sender, RoutedEventArgs e)
        {
            selectedWarehouseItem.Quantity = int.Parse(txtWineQuantity.Text);
            if (selectedWarehouseItem.Quantity > 0)
            {
                warehouseService.UpdateQuantityOfWine(selectedWarehouseItem);
            }
            else
            {
                warehouseService.RemoveWineFromWarehouse(selectedWarehouseItem.Warehouse, selectedWarehouseItem.Wine);
            }
                Close();
            FrmWarehouseWines frmWarehouseWines = new FrmWarehouseWines(selectedWarehouseItem.Warehouse, selectedUser);
            frmWarehouseWines.Show();

        }
    }
}
