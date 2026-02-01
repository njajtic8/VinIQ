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

        private void btnPrijava_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Unesite korisničko ime i lozinku!", "Upozorenje!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UserService userService = new UserService();

            User user = userService.GetUser(username, password);

            if (user != null)
            {
                CurrentUser = user;
                if (user.Type.ToLower() == "zaposlenik")
                {
                    MessageBox.Show("Uspješno ste se prijavili kao zaposlenik!", "Prijava uspješna!", MessageBoxButton.OK, MessageBoxImage.Information);

                    FrmHome frmHome = new FrmHome(user);
                    frmHome.Show();
                    this.Close();
                }
                else if(user.Type.ToLower() == "dostavljac")
                {
                    MessageBox.Show("Uspješno ste se prijavili kao dostavljac!", "Prijava uspješna!", MessageBoxButton.OK, MessageBoxImage.Information);

                    FrmHome frmHome = new FrmHome(user);
                    frmHome.Show();
                    this.Close();

                }
                else
                {

                    MessageBox.Show("Uspješno ste se prijavili kao kupac!", "Prijava uspješna!", MessageBoxButton.OK, MessageBoxImage.Information);

                    FrmHome frmHome = new FrmHome(user);
                    frmHome.Show();
                }
                this.Close();
            }


            else
            {
                MessageBox.Show("Pogrešno korisničko ime ili lozinka!", "Greška!", MessageBoxButton.OK, MessageBoxImage.Error);
                txtPassword.Clear();
            }


        }
    }
}

