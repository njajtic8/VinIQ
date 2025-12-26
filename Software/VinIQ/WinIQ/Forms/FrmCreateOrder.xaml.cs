using BusinessLogicLayer;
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
    /// Interaction logic for FrmCreateOrder.xaml
    /// </summary>
    public partial class FrmCreateOrder : Window
    {
        private CatalogService catalogService = new CatalogService();
        private OrderService orderService = new OrderService();
        private ObservableCollection<CartItem> kosarica = new ObservableCollection<CartItem>();
        public FrmCreateOrder()
        {
            InitializeComponent();
            dgKosarica.ItemsSource = kosarica;
            UcitajKataloge();
        }

        private void UcitajKataloge()
        {
            var katalozi = catalogService.GetCatalogs();
            cmbKatalog.ItemsSource = katalozi;
            cmbKatalog.DisplayMemberPath = "Name";
            
            if (katalozi.Count > 0)
            {
               cmbKatalog.SelectedIndex = 0;
            }
        }


        public class CartItem
        {
            public int WineId { get; set; }
            public string WineName { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }

            public int Total => (int)(Price * Quantity);
    
        }



        private void btnSpremiNarudzbu_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnOdustani_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnDodajUKosaricu_Click(object sender, RoutedEventArgs e)
        {

        }

        private void cmbKatalog_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
