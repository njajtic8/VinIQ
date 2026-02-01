using BusinessLogicLayer;
using DataAccesLayer;
using System;
using System.Collections.Generic;
using System.Globalization;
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
    public partial class FrmUpdateDeliveryNote : Window
    {
        private readonly DeliveryNoteService deliveryNoteService = new DeliveryNoteService();
        private readonly DeliveryNote original;

        public FrmUpdateDeliveryNote(DeliveryNote deliveryNote)
        {
            InitializeComponent();

            original = deliveryNote;

            // Prefill
            txtId.Text = original.Id_DeliveryNote.ToString();
            txtName.Text = original.Name;
            txtDate.Text = original.Date.ToString("yyyy-MM-dd");
            txtOrderId.Text = original.Order_ID.ToString();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Validacija name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Oznaka (Name) ne smije biti prazna.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validacija datuma
            if (!DateTime.TryParseExact(txtDate.Text.Trim(), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                MessageBox.Show("Datum mora biti u formatu yyyy-mm-dd.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Order_ID je read-only, ali svejedno parsamo
            if (!int.TryParse(txtOrderId.Text.Trim(), out int orderId) || orderId <= 0)
            {
                MessageBox.Show("Order ID nije ispravan.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var updated = new DeliveryNote
                {
                    Id_DeliveryNote = original.Id_DeliveryNote,
                    Name = txtName.Text.Trim(),
                    Date = date.Date,
                    Order_ID = orderId
                };

                bool ok = deliveryNoteService.UpdateDeliveryNote(updated);
                if (ok)
                {
                    MessageBox.Show("Otpremnica je ažurirana.", "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ažuriranje nije uspjelo.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}