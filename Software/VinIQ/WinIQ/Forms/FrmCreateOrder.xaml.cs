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

            MessageBox.Show($"Email: '{FrmLogin.CurrentUser.Email}'");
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

        private void cmbKatalog_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbKatalog.SelectedItem is Catalog katalog)
            {
                var vina = catalogService.GetAllWinesFromCatalog(katalog.Id_WineCatalog);
                dgVina.ItemsSource = vina;
            }
        }

        private void btnDodajUKosaricu_Click(object sender, RoutedEventArgs e)
        {
            if (dgVina.SelectedItem is Wine vino)
            {
                if (!int.TryParse(txtKolicina.Text, out int kolicina) || kolicina <= 0)
                {
                    MessageBox.Show("Unesite ispravnu količinu." ,"Upozorenje!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var postojeca = kosarica.FirstOrDefault(item => item.WineId == vino.Id_Wine);
                if (postojeca != null)
                {
                    postojeca.Quantity += kolicina;
                }
                else
                {
                    kosarica.Add(new CartItem
                    {
                        WineId = vino.Id_Wine,
                        WineName = vino.Name,
                        Price = vino.Price,
                        Quantity = kolicina
                    });
                }
                dgKosarica.Items.Refresh();
                AzurirajUkupno();
            }
            else
            {
                MessageBox.Show("Odaberite vino iz kataloga.", "Upozorenje!", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AzurirajUkupno()
        {
            int ukupno = kosarica.Sum(item => item.Total);
            lblUkupno.Text = $"Ukupno: {ukupno} €";
        }

        private void btnSpremiNarudzbu_Click(object sender, RoutedEventArgs e)
        {
            if (kosarica.Count == 0)
            {
                MessageBox.Show("Košarica je prazna!", "Upozorenje!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var orderItems = kosarica.Select(item => new OrderItem
            {
                Id_Wine = item.WineId,
                Quantity = item.Quantity,
            }).ToList();

            bool success = orderService.CreateOrder(FrmLogin.CurrentUser.ID_User, orderItems, FrmLogin.CurrentUser.Email);

            if (success) { 
                MessageBox.Show("Narudžba je uspješno kreirana.", "Informacija", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Narudžba nije kreirana zbog nedovoljnih zaliha.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnOdustani_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnUkloniIzKosarice_Click(object sender, RoutedEventArgs e)
        {
            if (dgKosarica.SelectedItem is CartItem stavka)
            {
                kosarica.Remove(stavka);
                dgKosarica.Items.Refresh();
                AzurirajUkupno();
            }
        }


    }
}
