using BusinessLogicLayer;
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

        }

        private void btnAddWarehouse_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnUpdateWarehouse_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnDeleteWarehouse_Click(object sender, RoutedEventArgs e)
        {

        }

        private void dgWarehouses_Load(object sender, RoutedEventArgs e)
        {
            dgWarehouses.ItemsSource = warehouseService.GetWarehouses();
            dgWarehouses.Columns[0].Visibility = Visibility.Hidden;
            dgWarehouses.Columns[3].Visibility = Visibility.Hidden;
            dgWarehouses.Columns[1].Header = "Naziv";
            dgWarehouses.Columns[1].Header = "Adresa";

        }
    }
}
