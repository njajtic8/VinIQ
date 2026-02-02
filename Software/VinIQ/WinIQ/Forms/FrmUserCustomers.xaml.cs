using BusinessLogicLayer;
using DataAccesLayer;
using System.Windows;
using System.Windows.Controls;

namespace WinIQ.Forms
{
    /// <summary>
    /// Interaction logic for FrmUserCustomers.xaml
    /// </summary>
    public partial class FrmUserCustomers : Window
    {
        private readonly UserCustomerService customerService = new UserCustomerService();

        public FrmUserCustomers()
        {
            InitializeComponent();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgCustomers.ItemsSource = customerService.GetCustomers(); // vraća samo Type="kupac"
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            // ova forma treba raditi s User entitetom (Type se automatski postavlja na "kupac")
            var frmAdd = new FrmAddUserCustomer();   // <- napravi/rename svoje add forme
            frmAdd.Owner = this;

            bool? result = frmAdd.ShowDialog();
            if (result == true)
                RefreshGrid();
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgCustomers.SelectedItem as User;
            if (selected == null)
            {
                MessageBox.Show("Molimo odaberite korisnika za izmjenu!", "Upozorenje",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // opcionalno: dohvat “svježeg” iz baze po ID (da izbjegneš EF tracking/old object)
            var fresh = customerService.GetCustomerById(selected.ID_User);
            if (fresh == null)
            {
                MessageBox.Show("Odabrani kupac više ne postoji u bazi.", "Upozorenje",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                RefreshGrid();
                return;
            }

            var frmUpdate = new FrmUpdateUserCustomer(fresh);
            frmUpdate.Owner = this;

            bool? result = frmUpdate.ShowDialog();
            if (result == true)
                RefreshGrid();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgCustomers.SelectedItem as User;
            if (selected == null)
            {
                MessageBox.Show("Molimo odaberite korisnika za brisanje!", "Upozorenje",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Jeste li sigurni da zelite izbrisati odabranog korisnika?",
                "Potvrda brisanja",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
                return;

            if (customerService.RemoveCustomer(selected))
            {
                MessageBox.Show("Korisnik uspjesno izbrisan!", "Obavijest",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Doslo je do greske prilikom brisanja korisnika!", "Greska",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgCustomers_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "ID_User":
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

                case "Adresa":
                    e.Column.Header = "Adresa";
                    break;

                case "Type":
                    e.Cancel = true; 
                    break;

                case "Password":
                    e.Cancel = true; 
                    break;

                case "Orders":
                    e.Cancel = true;
                    break;

                
            }
        }
    }
}