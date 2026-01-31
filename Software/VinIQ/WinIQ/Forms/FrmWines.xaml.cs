using BusinessLogicLayer;
using DataAccesLayer;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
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
    /// Interaction logic for FrmWines.xaml
    /// </summary>
    public partial class FrmWines : Window
    {
        
        private WineService wineService = new WineService();

        public FrmWines()
        {
            InitializeComponent();
            
        }
        
        

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            FrmAddNewWine frmAddNewWine = new FrmAddNewWine();
            frmAddNewWine.ShowDialog();
        }

        private List<Wine> LoadWines()
        {
            return wineService.GetWines().ToList();
        }

        private void dgWines_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }


        private void FillDataGrid()
        {
            var podaci = LoadWines();
            dgWines.ItemsSource = podaci;
            dgWines.Columns[0].Visibility = Visibility.Hidden;
            dgWines.Columns[5].Visibility = Visibility.Hidden;
            dgWines.Columns[6].Visibility = Visibility.Hidden;
            dgWines.Columns[7].Visibility = Visibility.Hidden;

            dgWines.Columns[1].Header = "Ime";
            dgWines.Columns[2].Header = "Sorta";
            dgWines.Columns[3].Header = "Godina proizvodnje";
            dgWines.Columns[4].Header = "Cijena";

        }
        private void dgWines_Loaded(object sender, RoutedEventArgs e)
        {
           FillDataGrid();
   
            
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            var selectedWine = dgWines.SelectedItem as Wine;
            if (selectedWine == null)
            {
                MessageBox.Show("Morate odabrati vino koje želite ažurirati", "Pogreška");
                return;
            }
            FrmUpdateWine frmUpdateWine = new FrmUpdateWine(selectedWine, true);
            Close();
            frmUpdateWine.Show();
            
  
        }


        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedWine = dgWines.SelectedItem as Wine;
            
            if (selectedWine != null)
            {
                try
                {
                    var messageBox = MessageBox.Show("Jeste li sigurni da želite obrisati vino: " + selectedWine.Name, "Oprez", MessageBoxButton.OKCancel);
                    if (messageBox == MessageBoxResult.OK)
                    {

                        wineService.RemoveWine(selectedWine);
                        MessageBox.Show("Uspješno obrisano vino", "Uspjeh");
                        FillDataGrid();
                    }
                }
                catch(DbUpdateException ex)
                {
                    MessageBox.Show("Vino prisutno u katalogu. Prvo izbrišite vino iz kataloga.", "Upozorenje");
                }
            }
            else MessageBox.Show("Morate odabrati vino za brisanje", "Greška");
        }
    }
}
