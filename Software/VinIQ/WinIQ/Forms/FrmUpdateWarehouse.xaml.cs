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
    /// Interaction logic for FrmUpdateWarehouse.xaml
    /// </summary>
    public partial class FrmUpdateWarehouse : Window
    {
        Warehouse selected = new Warehouse();
        WarehouseService warehouseService = new WarehouseService();
        User selectedUser;
        public FrmUpdateWarehouse(Warehouse warehouse, User user)
        {
            InitializeComponent();
            txtAdress.Text = warehouse.Adress;
            txtName.Text = warehouse.Name;
            selected = warehouse;
            selectedUser = user;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnUpdate(object sender, RoutedEventArgs e)
        {
            if (txtName.Text.Trim().Length > 0 && txtAdress.Text.Trim().Length > 3)
            {
                Warehouse newWarehouse = new Warehouse
                {
                    Id_Warehouse = selected.Id_Warehouse,
                    Name = txtName.Text,
                    Adress = txtAdress.Text

                };

                warehouseService.UpdateWarehouse(newWarehouse);
                FrmWarehouse frmWarehouse = new FrmWarehouse(selectedUser);
                Close();
                frmWarehouse.Show();
                
            }
            else MessageBox.Show("Morate unijeti ispravne podatke", "Pogreska");
        }
    }
}
