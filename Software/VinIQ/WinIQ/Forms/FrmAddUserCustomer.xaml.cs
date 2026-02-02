using BusinessLogicLayer;
using DataAccesLayer;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace WinIQ.Forms
{
    public partial class FrmAddUserCustomer : Window
    {
        private readonly UserCustomerService customerService = new UserCustomerService();

        public FrmAddUserCustomer()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // 1) osnovna validacija (obavezna polja)
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(pwdPassword.Password))
            {
                MessageBox.Show("Ime, prezime, e-mail, korisničko ime, adresa i lozinka su obavezni.",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2) OIB opcionalan, ali ako je unesen mora imati 11 znamenki
            string oib = txtOIB.Text?.Trim();
            if (!string.IsNullOrWhiteSpace(oib))
            {
                if (oib.Length != 11 || !oib.All(char.IsDigit))
                {
                    MessageBox.Show("OIB mora imati točno 11 znamenki.",
                        "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();

            // 3) provjera duplikata
            if (customerService.UsernameExists(username))
            {
                MessageBox.Show("Korisničko ime već postoji. Odaberi drugo.",
                    "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (customerService.EmailExists(email))
            {
                MessageBox.Show("E-mail već postoji. Odaberi drugi.",
                    "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(oib) && customerService.OibExists(oib))
            {
                MessageBox.Show("OIB već postoji. Provjeri podatke.",
                    "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 4) kreiranje User objekta
            var user = new User
            {
                // Ako ti je ID_User u bazi Identity -> ovo NE postavljaj.
                // Ali ti u entitetu imaš DatabaseGeneratedOption.None, pa moraš ručno.
                ID_User = GenerateNextUserId(),

                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                OIB = string.IsNullOrWhiteSpace(oib) ? null : oib,
                Email = email,
                Username = username,
                Adresa = txtAddress.Text.Trim(),
                Password = pwdPassword.Password

                // Type ne trebaš postavljati - repo ga postavlja na "kupac"
            };

            bool success = customerService.AddCustomer(user);

            if (success)
            {
                MessageBox.Show("Kupac je uspješno dodan.",
                    "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Došlo je do greške prilikom spremanja kupca.",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int GenerateNextUserId()
        {
            var UserService = new UserService();
            var allUsers = UserService.GetAllUsers();
            int maxId = allUsers.Any() ? allUsers.Max(u => u.ID_User) : 0;
            return maxId + 1;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}