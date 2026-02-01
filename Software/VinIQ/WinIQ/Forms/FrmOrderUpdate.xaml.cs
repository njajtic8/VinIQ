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
        User loggedUser;
        public FrmOrderUpdate(Order order, User user)
        {
            InitializeComponent();
            selectedOrder = order;
            loggedUser = user;
         }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtOrderNumber.Content = selectedOrder.Id_Order.ToString();
            cmbOrderStatus.ItemsSource = orderService.GetOrderStatuses();


            cmbOrderStatus.SelectedValue = selectedOrder.OrderStatus_ID;
        }

        private void cmbOrderStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
          }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            MailClient mailClient = new MailClient();

            var selectedStatusID = (int)cmbOrderStatus.SelectedValue;
            var staroStanje = selectedOrder.OrderStatu.Name;
            var novoStanje = cmbOrderStatus.SelectedItem;
            selectedOrder.OrderStatus_ID = selectedStatusID;



            
             orderService.UpdateOrder(selectedOrder);

           
            FrmOrders frmOrders = new FrmOrders(loggedUser);
            frmOrders.Show();
            Close();
            string mailPoruka = "Poštovani " + selectedOrder.User.FirstName + " " + selectedOrder.User.LastName  + "\n\n Vaša narudžba br.  "
              + selectedOrder.Id_Order + " je prešla iz stanja " + staroStanje + " u stanje " + novoStanje +".\n" + "\n\nS poštovanjem, VinIQ tim"
              ;
            ;

             
 
            mailClient.sendMail(mailPoruka, selectedOrder.User.Email);

        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
