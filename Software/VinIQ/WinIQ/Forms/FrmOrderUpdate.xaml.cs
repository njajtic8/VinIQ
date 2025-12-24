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
    /// Interaction logic for FrmOrderUpdate.xaml
    /// </summary>
    public partial class FrmOrderUpdate : Window
    {
        Order selectedOrder;
        OrderService orderService = new OrderService();
        public FrmOrderUpdate(Order order)
        {
            InitializeComponent();
            selectedOrder = order;
         }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtOrderNumber.Text = selectedOrder.Id_Order.ToString();
            cmbOrderStatus.ItemsSource = orderService.GetOrderStatuses();


            cmbOrderStatus.SelectedValue = selectedOrder.OrderStatus_ID;
        }

        private void cmbOrderStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
          }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var selectedStatusID = (int)cmbOrderStatus.SelectedValue;

            selectedOrder.OrderStatus_ID = selectedStatusID;

                           
             orderService.UpdateOrder(selectedOrder);

            FrmOrders frmOrders = new FrmOrders();
            frmOrders.Show();
            Close();


        }
    }
}
