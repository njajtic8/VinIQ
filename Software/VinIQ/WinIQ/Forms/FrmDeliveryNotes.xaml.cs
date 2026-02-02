using BusinessLogicLayer;
using DataAccesLayer; 
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace WinIQ.Forms
{
    public partial class FrmDeliveryNotes : Window
    {
        private readonly DeliveryNoteService deliveryNoteService = new DeliveryNoteService();
        private readonly DocumentExportService documentExportService = new DocumentExportService();
        private readonly OrderService orderService = new OrderService();

        public FrmDeliveryNotes()
        {
            InitializeComponent();
            LoadDeliveryNotes();
        }

        private void LoadDeliveryNotes()
        {
            dgDeliveryNotes.ItemsSource = deliveryNoteService.GetDeliveryNoteWithCustomers();
        }


        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            int? orderId = null;
            DateTime? date = null;
            string name = txtNameFilter.Text?.Trim();

            if (!string.IsNullOrWhiteSpace(txtOrderIdFilter.Text))
            {
                if (int.TryParse(txtOrderIdFilter.Text.Trim(), out int parsed))
                    orderId = parsed;
                else
                {
                    MessageBox.Show("Order ID mora biti broj.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(txtDateFilter.Text))
            {
                if (DateTime.TryParseExact(txtDateFilter.Text.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                    date = parsedDate.Date;
                else
                {
                    MessageBox.Show("Datum mora biti u formatu yyyy-mm-dd (npr. 2026-01-15).",
                        "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            dgDeliveryNotes.ItemsSource = deliveryNoteService.FilterDeliveryNotes(orderId, name, date);
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtOrderIdFilter.Clear();
            txtNameFilter.Clear();
            txtDateFilter.Clear();
            LoadDeliveryNotes();
        }


        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {


            var frm = new FrmAddDeliveryNote();
            frm.Owner = this;

            bool? result = frm.ShowDialog();
            if (result == true)
                LoadDeliveryNotes();
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgDeliveryNotes.SelectedItem as DeliveryNoteRow;
            if (selected == null)
            {
                MessageBox.Show("Odaberi otpremnicu iz liste.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }


            var dn = deliveryNoteService.GetDeliveryNoteById(selected.Id_DeliveryNote);
            if (dn == null)
            {
                MessageBox.Show("Otpremnica više ne postoji u bazi.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                LoadDeliveryNotes();
                return;
            }

            var frm = new FrmUpdateDeliveryNote(dn);
            frm.Owner = this;

            bool? result = frm.ShowDialog();
            if (result == true)
                LoadDeliveryNotes();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedRow = dgDeliveryNotes.SelectedItem as DeliveryNoteRow;
            if (selectedRow == null)
            {
                MessageBox.Show("Odaberi otpremnicu iz liste.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dn = deliveryNoteService.GetDeliveryNoteById(selectedRow.Id_DeliveryNote);
            if (dn == null)
            {
                MessageBox.Show("Otpremnica više ne postoji u bazi.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                LoadDeliveryNotes();
                return;
            }

            var confirm = MessageBox.Show(
                $"Jesi siguran da želiš obrisati otpremnicu '{dn.Name}'?\n(ID: {dn.Id_DeliveryNote})",
                "Potvrda brisanja",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            bool success = deliveryNoteService.RemoveDeliveryNote(dn);
            if (success)
            {
                MessageBox.Show("Otpremnica je obrisana.", "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadDeliveryNotes();
            }
            else
            {
                MessageBox.Show("Brisanje nije uspjelo.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void dgDeliveryNotes_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {

            if (e.PropertyType != null &&
                !e.PropertyType.IsPrimitive &&
                e.PropertyType != typeof(string) &&
                e.PropertyType != typeof(DateTime))
            {
                e.Cancel = true;
                return;
            }

            switch (e.PropertyName)
            {
                case "Id_DeliveryNote":
                    e.Column.Header = "ID";
                    break;
                case "Name":
                    e.Column.Header = "Oznaka";
                    break;
                case "Date":
                    e.Column.Header = "Datum";
                    if(e.Column is DataGridTextColumn textColumn)
                    {
                        textColumn.Binding = new System.Windows.Data.Binding("Date")
                        {
                            StringFormat = "yyyy-MM-dd"
                        };
                    }
                    break;
                case "Order_ID":
                    e.Column.Header = "Order ID";
                    break;
            }
        }
        private void btnDeliveryNotePdf_Click(object sender, RoutedEventArgs e)
        {
            var selectedRow = dgDeliveryNotes.SelectedItem as DeliveryNoteRow;
            if (selectedRow == null)
            {
                MessageBox.Show("Odaberi otpremnicu iz liste.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }


            var dn = deliveryNoteService.GetDeliveryNoteById(selectedRow.Id_DeliveryNote);
            if (dn == null)
            {
                MessageBox.Show("Otpremnica više ne postoji u bazi.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                LoadDeliveryNotes();
                return;
            }

            var fullOrder = orderService.GetOrderWithDetails(dn.Order_ID);
            if (fullOrder == null)
            {
                MessageBox.Show("Povezana narudžba nije pronađena.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string outDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ViniQ_PDF");
            string path = documentExportService.ExportDeliveryNotePdf(dn, fullOrder, fullOrder.OrderItems, outDir);

            MessageBox.Show($"PDF generiran:\n{path}", "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
    }
}