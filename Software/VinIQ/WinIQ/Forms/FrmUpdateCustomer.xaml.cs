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
    /// Interaction logic for FrmUpdateCustomer.xaml
    /// </summary>
    public partial class FrmUpdateCustomer : Window
    {
        private CustomerService customerService = new CustomerService();
        private Customer original;
        public FrmUpdateCustomer(Customer customer)
        {
            InitializeComponent();
            original = customer;

            txtFirstName.Text = customer.FirstName;
            txtLastName.Text = customer.LastName;
            txtOIB.Text = customer.OIB;
            txtEmail.Text = customer.Email;
            txtUsername.Text = customer.Username;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtOIB.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show(
                    "Sva polja su obavezna.",
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var updated = new Customer
            {
                Id_Customer = original.Id_Customer,
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                OIB = txtOIB.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = string.IsNullOrWhiteSpace(pwdPassword.Password) ? null : pwdPassword.Password
            };

            bool success = customerService.UpdateCustomer(updated);
            if(success)
            {
                MessageBox.Show(
                    "Podaci o korisniku su uspješno ažurirani.",
                    "Uspjeh",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show(
                    "Došlo je do greške prilikom ažuriranja podataka o korisniku.",
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
