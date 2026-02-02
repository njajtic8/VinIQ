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
    /// Interaction logic for FrmReports.xaml
    /// </summary>
    public partial class FrmReports : Window
    {
        private OrderService orderService = new OrderService();
        public FrmReports()
        {
            InitializeComponent();
            cmbTipIzvjestaja.SelectedIndex = 0;
            dpOd.SelectedDate = DateTime.Now.AddMonths(-1);
            dpDo.SelectedDate = DateTime.Now;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (cmbTipIzvjestaja.SelectedIndex < 0)
            {
                MessageBox.Show("Molimo odaberite tip izvještaja.", "Upozorenje!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var orders = orderService.GetOrders();

            if (dpOd.SelectedDate.HasValue)
            {
                orders = orders.Where(o => o.Date >= dpOd.SelectedDate.Value).ToList();
            }
            if (dpDo.SelectedDate.HasValue)
            {
                orders = orders.Where(o => o.Date <= dpDo.SelectedDate.Value).ToList();
            }
            if (orders.Count == 0)
            {
                MessageBox.Show("Nema narudžbi u odabranom razdoblju!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }


            if (rbTablicni.IsChecked == true)
            {


                switch (cmbTipIzvjestaja.SelectedIndex)
                {
                    case 0:
                        GenerirajPoKupcu(orders);
                        break;
                    case 1:
                        GenerirajPoVinu(orders);
                        break;
                    case 2:
                        GenerirajPoStatusu(orders);
                        break;
                    case 3:
                        GenerirajPoMjesecu(orders);
                        break;
                }
            }
            else if (rbGraficki.IsChecked == true)
            {
                string tipIzvjestaja = ((ComboBoxItem)cmbTipIzvjestaja.SelectedItem).Content.ToString();
                FrmReportChart frmChart = new FrmReportChart(orders, cmbTipIzvjestaja.SelectedIndex, tipIzvjestaja, orderService);
                frmChart.ShowDialog();
            }
        }

                private void GenerirajPoMjesecu(List<Order> orders)
                {
                    var rezultat = orders
                        .GroupBy(o => new { o.Date.Year, o.Date.Month })
                        .Select(g => new
                        {
                            Mjesec = $"{g.Key.Month}/{g.Key.Year}",
                            BrojNarudzbi = g.Count(),
                            UkupniPrihod = g.Sum(o => o.TotalAmount)
                        })
                        .OrderBy(x => x.Mjesec)
                        .ToList();

                    dgRezultati.ItemsSource = rezultat;
                }

        private void GenerirajPoStatusu(List<Order> orders)
        {
            var rezultat = orders
                .GroupBy(o => o.OrderStatu?.Name ?? "Nepoznat")
                .Select(g => new
                {
                    Status = g.Key,
                    BrojNarudzbi = g.Count(),
                    UkupniIznos = g.Sum(o => o.TotalAmount)
                })
                .ToList();

            dgRezultati.ItemsSource = rezultat;
        }

        private void GenerirajPoVinu(List<Order> orders)
        {
            var sveStavke = new List<OrderItem>();
            foreach (var order in orders)
            {
                var stavke = orderService.GetOrderItems(order.Id_Order);
                sveStavke.AddRange(stavke);
            }

            var rezultat = sveStavke
                .GroupBy(s => s.Wine?.Name ?? "Nepoznato")
                .Select(g => new
                {
                    Vino = g.Key,
                    UkupnoKolicina = g.Sum(s => s.Quantity),
                    UkupnoProizvodnja = g.Sum(s => s.Quantity * (s.Wine?.Price ?? 0))
                })
                .OrderByDescending(x => x.UkupnoKolicina)
                .ToList();

            dgRezultati.ItemsSource = rezultat;
        }

        private void GenerirajPoKupcu(List<Order> orders)
        {
            var rezultat = orders.GroupBy(o => o.User?.ToString() ?? "Nepoznat").Select(g => new
            {
                Kupac = g.Key,
                UkupnoNarudzbi = g.Count(),
                UkupnoIznos = g.Sum(o => o.TotalAmount)
            }).OrderByDescending(x => x.UkupnoIznos).ToList();

            dgRezultati.ItemsSource = rezultat;
        }
    }
}
