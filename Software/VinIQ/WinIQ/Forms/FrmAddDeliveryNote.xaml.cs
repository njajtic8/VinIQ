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
    public partial class FrmAddDeliveryNote : Window
    {
        private readonly DeliveryNoteService deliveryNoteService = new DeliveryNoteService();

        public FrmAddDeliveryNote()
        {
            InitializeComponent();

             txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtName.Text = "Generira se automatski";
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
             if (string.IsNullOrWhiteSpace(txtOrderId.Text) || !int.TryParse(txtOrderId.Text.Trim(), out int orderId) || orderId <= 0)
            {
                MessageBox.Show("Upiši ispravan Order ID (pozitivan broj).", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

             if (!DateTime.TryParseExact(txtDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
            {
                MessageBox.Show("Datum mora biti u formatu yyyy-mm-dd.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                 var dn = new DeliveryNote
                {
                    Order_ID = orderId,
                    Date = date.Date,
                    Name = "TEMP"
                };

                bool added = deliveryNoteService.AddDeliveryNote(dn);
                if (!added)
                {
                    MessageBox.Show("Spremanje otpremnice nije uspjelo.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                 var last = deliveryNoteService.GetDeliveryNotes()
                                              .OrderByDescending(x => x.Id_DeliveryNote)
                                              .FirstOrDefault();

                if (last != null && last.Name == "TEMP" && last.Order_ID == orderId)
                {
                    last.Name = $"DN-{DateTime.Today:yyyy}-{last.Id_DeliveryNote:000000}";
                    deliveryNoteService.UpdateDeliveryNote(last);

                    txtName.Text = last.Name;
                }

                MessageBox.Show("Otpremnica je kreirana.", "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
