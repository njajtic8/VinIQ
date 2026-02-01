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
    /// Interaction logic for FrmHome.xaml
    /// </summary>
    public partial class FrmHome : Window
    {
        public FrmHome()
        {
            InitializeComponent();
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
            WineCatalogHome wineCatalogHome = new WineCatalogHome();
            wineCatalogHome.Show();
 
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            FrmOrders frmOrders = new FrmOrders();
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
            FrmWarehouse frmWarehouse = new FrmWarehouse();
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
    }
}
