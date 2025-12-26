using BusinessLogicLayer;
using DataAccesLayer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for FrmOrderDetails.xaml
    /// </summary>
    public partial class FrmOrderDetails : Window
    {
        private Order order;
        private OrderService orderService = new OrderService();

        public FrmOrderDetails(Order selectedOrder)
        {
            InitializeComponent();
            order = selectedOrder;
            UcitajDetalje();
        }

        private void UcitajDetalje()
        {
            lblNaslov.Text = $"Narudžba #{order.Id_Order}";
            lblDatum.Text = order.Date.ToString("dd.MM.yyyy");
            lblKupac.Text = order.User?.ToString() ?? "N/A";
            lblStatus.Text = order.OrderStatu?.Name ?? "N/A";
            lblUkupno.Text = $"{order.TotalAmount} €";

            
            var stavke = orderService.GetOrderItems(order.Id_Order);
            dgStavke.ItemsSource = stavke;

        }

        public FrmOrderDetails()
        {
            InitializeComponent();
        }

        private void btnZatvori_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
