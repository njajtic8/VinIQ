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
using LiveCharts;
using LiveCharts.Wpf;
using BusinessLogicLayer;
using DataAccesLayer;

namespace WinIQ.Forms
{
    /// <summary>
    /// Interaction logic for FrmReportChart.xaml
    /// </summary>
    public partial class FrmReportChart : Window
    {
        public FrmReportChart(List<Order> orders, int tipIndex, string tipNaziv, OrderService orderService)
        {
            InitializeComponent();
            lblNaslov.Text = tipNaziv;
            GenerirajGraf(orders, tipIndex, orderService);
        }

        private void GenerirajGraf(List<Order> orders, int tipIndex, OrderService orderService)
        {
            List<string> labels = new List<string>();
            ChartValues<double> values = new ChartValues<double>();

            switch (tipIndex)
            {
                case 0: 
                    var poKupcu = orders
                        .GroupBy(o => o.User != null ? o.User.FirstName + " " + o.User.LastName : "Nepoznat")
                        .Select(g => new { Naziv = g.Key, Vrijednost = (double)g.Sum(o => o.TotalAmount) })
                        .OrderByDescending(x => x.Vrijednost)
                        .Take(10)
                        .ToList();

                    foreach (var item in poKupcu)
                    {
                        labels.Add(item.Naziv);
                        values.Add(item.Vrijednost);
                    }
                    break;

                case 1: 
                    var sveStavke = new List<OrderItem>();
                    foreach (var order in orders)
                    {
                        var stavke = orderService.GetOrderItems(order.Id_Order);
                        sveStavke.AddRange(stavke);
                    }

                    var poVinu = sveStavke
                        .GroupBy(s => s.Wine?.Name ?? "Nepoznato")
                        .Select(g => new { Naziv = g.Key, Vrijednost = (double)g.Sum(s => s.Quantity) })
                        .OrderByDescending(x => x.Vrijednost)
                        .Take(10)
                        .ToList();

                    foreach (var item in poVinu)
                    {
                        labels.Add(item.Naziv);
                        values.Add(item.Vrijednost);
                    }
                    break;

                case 2: 
                    var poStatusu = orders
                        .GroupBy(o => o.OrderStatu?.Name ?? "Nepoznat")
                        .Select(g => new { Naziv = g.Key, Vrijednost = (double)g.Count() })
                        .ToList();

                    foreach (var item in poStatusu)
                    {
                        labels.Add(item.Naziv);
                        values.Add(item.Vrijednost);
                    }
                    break;

                case 3: 
                    var poMjesecu = orders
                        .GroupBy(o => new { o.Date.Year, o.Date.Month })
                        .Select(g => new { Naziv = $"{g.Key.Month}/{g.Key.Year}", Vrijednost = (double)g.Sum(o => o.TotalAmount) })
                        .OrderBy(x => x.Naziv)
                        .ToList();

                    foreach (var item in poMjesecu)
                    {
                        labels.Add(item.Naziv);
                        values.Add(item.Vrijednost);
                    }
                    break;
            }

            columnSeries.Values = values;
            axisX.Labels = labels;
        }

        private void btnZatvori_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
