using BusinessLogicLayer;
using DataAccesLayer;
using EntitiesLayer.Analysis;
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
    /// Interaction logic for FrmProfitabilityAnalysis.xaml
    /// </summary>
    public partial class FrmProfitabilityAnalysis : Window
    {
        private AnalysisService analysisService = new AnalysisService();
        private UserService userService = new UserService();
        private WineService wineService = new WineService();

        public FrmProfitabilityAnalysis()
        {
            InitializeComponent();
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            cmbObjektAnalize.SelectedIndex = 0;
            dpOd.SelectedDate = DateTime.Now.AddMonths(-6);
            dpDo.SelectedDate = DateTime.Now;


            var kupci = userService.GetAllUsers();
            cmbKupac.ItemsSource = kupci;
            cmbKupac.DisplayMemberPath = "Username";

            var vina = wineService.GetWines();
            cmbProizvod.ItemsSource = vina;
            cmbProizvod.DisplayMemberPath = "Name";
        }

        private void btnPokreniAnalizu_Click(object sender, RoutedEventArgs e)
        {
            if (cmbObjektAnalize.SelectedIndex < 0)
            {
                MessageBox.Show("Odaberite objekt analize!", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            var criteria = new ProfitCriteria
            {
                ObjectType = (ProfitObjectType)cmbObjektAnalize.SelectedIndex,
                DateFrom = dpOd.SelectedDate,
                DateTo = dpDo.SelectedDate
            };


            if (cmbKupac.SelectedItem is User kupac)
            {
                criteria.CustomerId = kupac.ID_User;
            }

            if (cmbProizvod.SelectedItem is Wine vino)
            {
                criteria.WineId = vino.Id_Wine;
            }


            var report = analysisService.GenerateReport(criteria);

            if (report.Items.Count == 0)
            {
                MessageBox.Show("Nema podataka za odabrane kriterije!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                dgRezultati.ItemsSource = null;
                lblUkupno.Text = "";
                return;
            }

            if (rbTablicni.IsChecked == true)
            {

                dgRezultati.ItemsSource = report.Items;
                lblUkupno.Text = $"Ukupno - Prihod: {report.TotalRevenue:N2} €  |  Trošak: {report.TotalCost:N2} €  |  Profit: {report.TotalProfit:N2} €";
            }
            else
            {

                string tipAnalize = ((ComboBoxItem)cmbObjektAnalize.SelectedItem).Content.ToString();
                var frmChart = new FrmProfitabilityChart(report.Items, tipAnalize);
                frmChart.ShowDialog();
            }
        }

        private void btnOcistiKupca_Click(object sender, RoutedEventArgs e)
        {
            cmbKupac.SelectedItem = null;
        }

        private void btnOcistiProizvod_Click(object sender, RoutedEventArgs e)
        {
            cmbProizvod.SelectedItem = null;
        }
    }
}
