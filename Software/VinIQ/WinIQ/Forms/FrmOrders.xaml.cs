using BusinessLogicLayer;
using DataAccesLayer;
using System;
using System.IO;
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
using System.Diagnostics;

namespace WinIQ.Forms
{
    /// <summary>
    /// Interaction logic for FrmOrders.xaml
    /// </summary>
    public partial class FrmOrders : Window
    {
        OrderService orderService = new OrderService();
        DeliveryNoteService deliveryNoteService = new DeliveryNoteService();
        private readonly DocumentExportService documentExportService = new DocumentExportService();
        User loggedUser;
        private List<Order> sveNarudzbe;

        public FrmOrders(User user)
        {

            InitializeComponent();
            loggedUser = user;
            ShowButtons(loggedUser);

        }


        private void loadDgOrders(object sender, RoutedEventArgs e)
        {
            showOrders();
            UcitajFiltere();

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

            if (loggedUser.Type.ToLower() == "zaposlenik")
                sveNarudzbe = orderService.GetOrders();
            else
                sveNarudzbe = orderService.GetOrdersFromUser(loggedUser);

            dgOrders.ItemsSource = sveNarudzbe;

        }

        private void UcitajFiltere()
        {

            cmbFilterStatus.Items.Clear();
            cmbFilterStatus.Items.Add("Svi statusi");
            var statusi = orderService.GetOrderStatuses();
            foreach (var status in statusi)
            {
                cmbFilterStatus.Items.Add(status.Name);
            }
            cmbFilterStatus.SelectedIndex = 0;


            cmbFilterKupac.Items.Clear();
            cmbFilterKupac.Items.Add("Svi kupci");
            if (loggedUser.Type.ToLower() == "zaposlenik" && sveNarudzbe != null)
            {
                var kupci = sveNarudzbe
                    .Where(o => o.User != null)
                    .Select(o => o.User.FirstName + " " + o.User.LastName)
                    .Distinct()
                    .ToList();

                foreach (var kupac in kupci)
                {
                    cmbFilterKupac.Items.Add(kupac);
                }
            }
            cmbFilterKupac.SelectedIndex = 0;
        }

        private void btnFiltriraj_Click(object sender, RoutedEventArgs e)
        {
            if (sveNarudzbe == null) return;

            var filtrirano = sveNarudzbe.AsEnumerable();


            if (cmbFilterKupac.SelectedIndex > 0)
            {
                string odabraniKupac = cmbFilterKupac.SelectedItem.ToString();
                filtrirano = filtrirano.Where(o => o.User != null &&
                    (o.User.FirstName + " " + o.User.LastName) == odabraniKupac);
            }

            if (cmbFilterStatus.SelectedIndex > 0)
            {
                string odabraniStatus = cmbFilterStatus.SelectedItem.ToString();
                filtrirano = filtrirano.Where(o => o.OrderStatu != null &&
                    o.OrderStatu.Name == odabraniStatus);
            }

            dgOrders.ItemsSource = filtrirano.ToList();
        }

        private void btnOcistiFiltere_Click(object sender, RoutedEventArgs e)
        {
            cmbFilterKupac.SelectedIndex = 0;
            cmbFilterStatus.SelectedIndex = 0;
            dgOrders.ItemsSource = sveNarudzbe;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var selectedOrder = dgOrders.SelectedItem as Order;
            FrmOrderUpdate frmOrderUpdate = new FrmOrderUpdate(selectedOrder, loggedUser);
 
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
            UcitajFiltere();

            dgOrders.Columns[0].Header = "Broj narudžbe";
            dgOrders.Columns[1].Header = "Datum";
            dgOrders.Columns[2].Header = "Ukupna cijena";
            dgOrders.Columns[3].Visibility = Visibility.Hidden;
            dgOrders.Columns[4].Visibility = Visibility.Hidden;
            dgOrders.Columns[5].Header = "Kupac";
            dgOrders.Columns[6].Header = "Status narudžbe";
            dgOrders.Columns[7].Visibility = Visibility.Hidden;

        }
        private void btnCreateDeliveryNote_Click(object sender, RoutedEventArgs e)
        {
            var selectedOrder = dgOrders.SelectedItem as Order;
            if (selectedOrder == null)
            {
                MessageBox.Show("Molimo odaberite narudžbu za koju želite kreirati otpremnicu.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            bool created = deliveryNoteService.CreateFromOrder(selectedOrder.Id_Order, out string msg);
            if (created)
            {
                MessageBox.Show(msg, "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(msg, "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void btnOrderPdf_Click(object sender, RoutedEventArgs e)
        {
            var selectedOrder = dgOrders.SelectedItem as Order;
            if(selectedOrder == null)
            {
                MessageBox.Show("Odaberi narudžbu iz liste.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var fullOrder = orderService.GetOrderWithDetails(selectedOrder.Id_Order);
            if(fullOrder == null)
            {
                MessageBox.Show("Narudžba nije pronađena u bazi", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string outDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "VinIQ_PDF");
            string path = documentExportService.ExportOrderPdf(fullOrder, fullOrder.OrderItems, outDir);

            MessageBox.Show($"PDF generiran:\n{path}", "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);

            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });

        }

        private void ShowButtons(User user)
        {
            if(user.Type.ToLower() == "zaposlenik")
            {
                btnCreateNewOrder.Visibility = Visibility.Collapsed;

            }
            else
            {
                btnChangeOrderStatus.Visibility = Visibility.Collapsed;
                btnCreateDeliveryNote.Visibility = Visibility.Collapsed;
                
            }
        }
    }
}
