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
    /// Interaction logic for FrmUpdateWine.xaml
    /// </summary>
    public partial class FrmUpdateWine : Window
    {
        Wine selectedWine;
        WineService wineService = new WineService();
        bool formPath;
        public FrmUpdateWine(Wine wine, bool selection)
        {
            InitializeComponent();
            selectedWine = wine;
            formPath = selection;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtWineName.Text = selectedWine.Name;
            txtWinePrice.Text = selectedWine.Price.ToString();
            txtWineSort.Text = selectedWine.Sort;
            txtWineYear.Text = selectedWine.VintageYear.ToString();
        }

        private void btnUpdateWine_Click(object sender, RoutedEventArgs e)
        {
             selectedWine.Name = txtWineName.Text;
            selectedWine.Price = int.Parse(txtWinePrice.Text);
            selectedWine.Sort = txtWineSort.Text;
            selectedWine.VintageYear = int.Parse(txtWineYear.Text);
        
            var result = wineService.UpdateWine(selectedWine);

            if (formPath == true && result)
            {
                MessageBox.Show("Uspješno ažurirano vino", "Uspjeh");
                Close();
                FrmWines frmWines = new FrmWines();
                frmWines.ShowDialog();
            }
            else
            {
                MessageBox.Show("Uspješno ažurirano vino", "Uspjeh");
                Close();
            }
            
            

            

            
        }

        
    }
}
