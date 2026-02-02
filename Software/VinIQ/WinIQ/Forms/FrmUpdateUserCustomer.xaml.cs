using BusinessLogicLayer;
using DataAccesLayer;
using System.Linq;
using System.Windows;

namespace WinIQ.Forms
{
    public partial class FrmUpdateUserCustomer : Window
    {
        private readonly UserCustomerService customerService = new UserCustomerService();
        private readonly User original;

        public FrmUpdateUserCustomer(User customer)
        {
            InitializeComponent();
            original = customer;

            txtFirstName.Text = customer.FirstName;
            txtLastName.Text = customer.LastName;
            txtOIB.Text = customer.OIB;
            txtEmail.Text = customer.Email;
            txtUsername.Text = customer.Username;
            txtAddress.Text = customer.Adresa;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Ime, prezime, e-mail, korisničko ime i adresa su obavezni.",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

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

            int currentId = original.ID_User;

            if (customerService.UsernameExists(username, currentId))
            {
                MessageBox.Show("Korisničko ime već postoji. Odaberi drugo.",
                    "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (customerService.EmailExists(email, currentId))
            {
                MessageBox.Show("E-mail već postoji. Odaberi drugi.",
                    "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(oib) && customerService.OibExists(oib, currentId))
            {
                MessageBox.Show("OIB već postoji. Provjeri podatke.",
                    "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var updated = new User
            {
                ID_User = original.ID_User,       // obavezno
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                OIB = string.IsNullOrWhiteSpace(oib) ? null : oib,
                Email = email,
                Username = username,
                Adresa = txtAddress.Text.Trim(),

                // ako je prazno, repo neće mijenjati lozinku (jer ti tako radi Update)
                Password = string.IsNullOrWhiteSpace(pwdPassword.Password) ? null : pwdPassword.Password,

                // Type ne diramo (repo filtrira i čuva kupca)
                Type = original.Type
            };

            bool success = customerService.UpdateCustomer(updated);

            if (success)
            {
                MessageBox.Show("Podaci o korisniku su uspješno ažurirani.",
                    "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Došlo je do greške prilikom ažuriranja podataka o korisniku.",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}