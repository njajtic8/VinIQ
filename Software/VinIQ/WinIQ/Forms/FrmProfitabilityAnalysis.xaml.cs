using BusinessLogicLayer;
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


            var kupci = userService.GetUser();
            cmbKupac.ItemsSource = kupci;
            cmbKupac.DisplayMemberPath = "Username";

            var vina = wineService.GetWines();
            cmbProizvod.ItemsSource = vina;
            cmbProizvod.DisplayMemberPath = "Name";
        }
    }
}
