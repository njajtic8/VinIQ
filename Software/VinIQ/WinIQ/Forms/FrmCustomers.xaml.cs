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
    /// Interaction logic for FrmCustomers.xaml
    /// </summary>
    public partial class FrmCustomers : Window
    {
        private CustomerService customerService = new CustomerService();
        public FrmCustomers()
        {
            InitializeComponent();
            dgCustomers.ItemsSource = customerService.GetCustomers();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            FrmAddCustomer frmAddCustomer = new FrmAddCustomer();
            frmAddCustomer.Owner = this;
            bool? result = frmAddCustomer.ShowDialog();
            if (result == true)
            {
                dgCustomers.ItemsSource = customerService.GetCustomers();
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgCustomers.SelectedItem as Customer;
            if (selected != null)
            {
                FrmUpdateCustomer frmUpdateCustomer = new FrmUpdateCustomer(selected);
                frmUpdateCustomer.Owner = this;
                bool? result = frmUpdateCustomer.ShowDialog();
                if (result == true)
                {
                    dgCustomers.ItemsSource = customerService.GetCustomers();
                }
            }
            else
            {
                MessageBox.Show("Molimo odaberite korisnika za izmjenu!", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgCustomers.SelectedItem as Customer;
            if (selected == null)
            {
                MessageBox.Show("Molimo odaberite korisnika za brisanje!", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var confirm = MessageBox.Show("Jeste li sigurni da zelite izbrisati odabranog korisnika?", "Potvrda brisanja", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }
            if (customerService.RemoveCustomer(selected))
            {
                MessageBox.Show("Korisnik uspjesno izbrisan!", "Obavijest", MessageBoxButton.OK, MessageBoxImage.Information);
                dgCustomers.ItemsSource = customerService.GetCustomers();
            }
            else
            {
                MessageBox.Show("Doslo je do greske prilikom brisanja korisnika!", "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void dgCustomers_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Id_Customer":
                    e.Column.Header = "ID";
                    break;

                case "FirstName":
                    e.Column.Header = "Ime";
                    break;

                case "LastName":
                    e.Column.Header = "Prezime";
                    break;

                case "OIB":
                    e.Column.Header = "OIB";
                    break;

                case "Email":
                    e.Column.Header = "E-mail";
                    break;

                case "Username":
                    e.Column.Header = "Korisnicko ime";
                    break;

                case "Password":
                    e.Cancel = true;
                    break;
            }
        }
    }
}
