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
    /// Interaction logic for FrmOrders.xaml
    /// </summary>
    public partial class FrmOrders : Window
    {
        OrderService orderService = new OrderService();
        public FrmOrders()
        {
            InitializeComponent();
        }

        private void loadDgOrders(object sender, RoutedEventArgs e)
        {
            showOrders();
            dgOrders.Columns[0].Header = "Broj narudžbe";
            dgOrders.Columns[1].Header = "Datum";
            dgOrders.Columns[2].Header = "Ukupna cijena";
            dgOrders.Columns[3].Visibility = Visibility.Hidden;
            dgOrders.Columns[4].Visibility = Visibility.Hidden;
            dgOrders.Columns[5].Header = "Kupac";
            dgOrders.Columns[6].Header = "Status narudžbe";
            dgOrders.Columns[7].Visibility = Visibility.Hidden;




        }

        public void showOrders()
        {
            dgOrders.ItemsSource = orderService.GetOrders();

        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var selectedOrder = dgOrders.SelectedItem as Order;
            FrmOrderUpdate frmOrderUpdate = new FrmOrderUpdate(selectedOrder);
 
             frmOrderUpdate.Show();
            Close();

        }

        private void btnDecline_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnShowOrder_click(object sender, RoutedEventArgs e)
        {
            var selectedOrder = dgOrders.SelectedItem as Order;

            if (selectedOrder == null)
            {
                                MessageBox.Show("Molimo odaberite narudžbu za prikaz.", "Upozorenje!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FrmOrderDetails frmOrderDetails = new FrmOrderDetails(selectedOrder);
            frmOrderDetails.ShowDialog();
        }

        private void btnCreateNewOrder_Click(object sender, RoutedEventArgs e)
        {
            FrmCreateOrder frmCreateOrder = new FrmCreateOrder();
            frmCreateOrder.ShowDialog();


            showOrders();

        }
    }
}
