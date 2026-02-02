using DataAccesLayer;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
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
using System.IO;


namespace WinIQ.Forms
{
    /// <summary>
    /// Interaction logic for FrmHome.xaml
    /// </summary>
    public partial class FrmHome : Window
    {
        User loggedUser;
        public FrmHome(User user)
        {
            InitializeComponent();
            loggedUser = user;
            ShowButtons(user);
            txtUser.Text = user.Username;

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnWines_Click(object sender, RoutedEventArgs e)
        {
            FrmWines frmWines = new FrmWines();
            frmWines.ShowDialog();

        }

        private void btnWineCatalog_Click(object sender, RoutedEventArgs e)
        {
            WineCatalogHome wineCatalogHome = new WineCatalogHome(loggedUser);
            wineCatalogHome.Show();

        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            FrmOrders frmOrders = new FrmOrders(loggedUser);
            frmOrders.Show();
        }

        private void btnCustomers_Click(object sender, RoutedEventArgs e)
        {
            FrmCustomers frmCustomers = new FrmCustomers();
            frmCustomers.Show();
        }

        private void btnDeliveryNote_Click(object sender, RoutedEventArgs e)
        {
            FrmDeliveryNotes frmDeliveryNotes = new FrmDeliveryNotes();
            frmDeliveryNotes.Show();
        }

        private void btnWarehouse_Click(object sender, RoutedEventArgs e)
        {
            FrmWarehouse frmWarehouse = new FrmWarehouse(loggedUser);
            frmWarehouse.Show();

        }

        private void btnReports_Click(object sender, RoutedEventArgs e)
        {
            FrmReports frmReports = new FrmReports();
            frmReports.Show();
        }

        private void btnAnaliza_Click(object sender, RoutedEventArgs e)
        {
            FrmProfitabilityAnalysis frmProfitabilityAnalysis = new FrmProfitabilityAnalysis();
            frmProfitabilityAnalysis.Show();
        }

        private void ShowButtons(User user)
        {
            if (user.Type == "kupac")
            {
                btnAnaliza.Visibility = Visibility.Collapsed;
                btnCustomers.Visibility = Visibility.Collapsed;
                btnDeliveryNote.Visibility = Visibility.Collapsed;
                btnWarehouse.Visibility = Visibility.Collapsed;
                btnReports.Visibility = Visibility.Collapsed;
                btnWines.Visibility = Visibility.Collapsed;

            }
            else if (user.Type == "dostavljac")
            {
                btnAnaliza.Visibility = Visibility.Collapsed;
                btnCustomers.Visibility = Visibility.Collapsed;
                btnDeliveryNote.Visibility = Visibility.Collapsed;
                btnReports.Visibility = Visibility.Collapsed;
                btnWines.Visibility = Visibility.Collapsed;
                btnWineCatalog.Visibility = Visibility.Collapsed;
                btnOrders.Visibility = Visibility.Collapsed;

            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                string pdfPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Help",
                    "Korisnička dokumentacija.pdf"
                );

                if (File.Exists(pdfPath))
                {
                    Process.Start(pdfPath);
                }
                else
                {
                    MessageBox.Show("Korisnička dokumentacija nije pronađena.");
                }
            }


        }

    }
}
