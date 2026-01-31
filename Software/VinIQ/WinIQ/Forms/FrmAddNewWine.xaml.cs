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
    /// Interaction logic for FrmAddNewWine.xaml
    /// </summary>
    public partial class FrmAddNewWine : Window 
    {
        private WineService wineService = new WineService();
        public FrmAddNewWine()
        {
            InitializeComponent();
          }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {

            if (txtPrice.Text.Trim().Length > 0 && txtSort.Text.Trim().Length > 0 && txtWineName.Text.Trim().Length > 3 && txtYear.Text.Trim().Length > 3)
            {
                Wine wine = new Wine
                {
                    Name = txtWineName.Text,
                    Sort = txtSort.Text,
                    Price = int.Parse(txtPrice.Text),
                    VintageYear = int.Parse(txtYear.Text)
                };



                var result = wineService.AddWine(wine);
                if (result)
                {
                    MessageBox.Show("Uspješno dodano vino!", "Uspješno dodavanje", MessageBoxButton.OK);
                    Close();
                }


            }
            else MessageBox.Show("Morate upisati podatke u sva polja", "Neispravan upis",MessageBoxButton.OK);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
