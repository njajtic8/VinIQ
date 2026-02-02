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
    /// Interaction logic for FrmWarehouseWines.xaml
    /// </summary>
    public partial class FrmWarehouseWines : Window
    {
        Warehouse selectedWarehouse;
        WarehouseService warehouseService = new WarehouseService();
        User selectedUser;
        public FrmWarehouseWines(Warehouse warehouse, User user)
        {
            InitializeComponent();
            selectedWarehouse = warehouse;
            selectedUser = user;
            showButtons(selectedUser);
        }

        private void ShowData()
        {
            lblWarehouseName.Content = selectedWarehouse.Name;
            dgWarehouseWines.ItemsSource = warehouseService.GetWinesInWarehouse(selectedWarehouse);
            dgWarehouseWines.Columns[2].Header = "Vino";
            dgWarehouseWines.Columns[3].Header = "Količina";
            dgWarehouseWines.Columns[0].Visibility = Visibility.Hidden;
            dgWarehouseWines.Columns[1].Visibility = Visibility.Hidden;
            dgWarehouseWines.Columns[4].Visibility = Visibility.Hidden;

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ShowData();

        }

        private void btnUpdateQuantity_Click(object sender, RoutedEventArgs e)
        {
            var selectedWarehouseItem = dgWarehouseWines.SelectedItem as WarehouseItem;
            if (selectedWarehouseItem != null)
            {
                FrmUpdateWineQuantity frmUpdateWineQuantity = new FrmUpdateWineQuantity(selectedWarehouseItem, selectedUser);
                frmUpdateWineQuantity.Show();
                Close();
            }
            else MessageBox.Show("Potrebno je odabrati vino za ažuriranje", "Upozorenje");
        }

        private void btnDeleteWine_Click(object sender, RoutedEventArgs e)
        {
            var selectedWine = dgWarehouseWines.SelectedItem as WarehouseItem;
            if (selectedWine != null)
            {
                var rezultat = MessageBox.Show("Jeste li sigurni da želite obrisati vino: " + selectedWine.Wine.Name + "?","Upozorenje", MessageBoxButton.YesNo);

                if (rezultat == MessageBoxResult.Yes)
                {
                    warehouseService.RemoveWineFromWarehouse(selectedWine.Warehouse, selectedWine.Wine);
                    ShowData();
                }
            }
            else MessageBox.Show("Potrebno je odabrati vino za brisanje", "Upozorenje");



        }

        private void btnAddNewWine_Click(object sender, RoutedEventArgs e)
        {
            FrmAddNewWineIntoWarehouse frm = new FrmAddNewWineIntoWarehouse(selectedWarehouse, selectedUser);
            frm.Show();
            Close();
        }

        private void showButtons(User user)
        {
            if(user.Type == "dostavljac")
            {
                btnUpdateQuantity.Visibility = Visibility.Collapsed;
                btnDeleteWine.Visibility = Visibility.Collapsed;
            }
        }
    }
}
