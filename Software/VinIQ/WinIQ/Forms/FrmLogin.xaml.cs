using BusinessLogicLayer;
using DataAccesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    /// Interaction logic for FrmLogin.xaml
    /// </summary>
    public partial class FrmLogin : Window
    {
        public static User CurrentUser { get; set; }

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Unesite korisničko ime i lozinku!", "Upozorenje!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UserService userService = new UserService();

            User worker = userService.GetWorker(username, password);

            if (worker != null)
            {
                CurrentUser = worker;
                MessageBox.Show("Uspješno ste se prijavili kao zaposlenik!", "Prijava uspješna!", MessageBoxButton.OK, MessageBoxImage.Information);

                FrmHome frmHome = new FrmHome();
                frmHome.Show();
                this.Close();
                return;
            }

            User customer = userService.GetCustomer(username, password);

            if (customer != null)
            {
                CurrentUser = customer;
                MessageBox.Show("Uspješno ste se prijavili kao kupac!", "Prijava uspješna!", MessageBoxButton.OK, MessageBoxImage.Information);

                FrmHome frmHome = new FrmHome();
                frmHome.Show();
                this.Close();
                return;
            }

            MessageBox.Show("Pogrešno korisničko ime ili lozinka!", "Greška!", MessageBoxButton.OK, MessageBoxImage.Error);
            txtPassword.Clear();
        }


    }
}
