using EntitiesLayer.Analysis;
using LiveCharts;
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
    /// Interaction logic for FrmProfitabilityChart.xaml
    /// </summary>
    public partial class FrmProfitabilityChart : Window
    {
        public FrmProfitabilityChart(List<ProfitData> rezultati, string tipAnalize)
        {
            InitializeComponent();
            lblNaslov.Text = $"Analiza profitabilnosti - {tipAnalize}";
            GenerirajGraf(rezultati);
        }

        private void GenerirajGraf(List<ProfitData> rezultati)
        {
            var labels = new List<string>();
            var profitValues = new ChartValues<double>();

            foreach (var item in rezultati.Take(10))
            {
                labels.Add(item.ObjectKey);
                profitValues.Add((double)item.Profit);
            }

            seriesProfit.Values = profitValues;
            axisX.Labels = labels;
        }

        private void btnZatvori_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
