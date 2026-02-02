using BusinessLogicLayer.Pdf;
using DataAccesLayer;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BusinessLogicLayer
{
    public class DocumentExportService
    {
        public string ExportOrderPdf(Order order, IEnumerable<OrderItem> items, string outputDir)
        {
            string fileName = $"Order_{order.Id_Order}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
            string path = Path.Combine(outputDir, fileName);

            PdfGenerator.SavePdf(path, doc =>
            {
                var title = new Paragraph("ViniQ - Narudžbenica", PdfGenerator.F(18, Font.BOLD))
                {
                    Alignment = Element.ALIGN_CENTER
                };
                doc.Add(title);
                doc.Add(new Paragraph(" ", PdfGenerator.F(10)));

                var info = PdfGenerator.Table(1, 2);
                info.AddCell(PdfGenerator.Cell("Broj narudžbe:", PdfGenerator.F(11, Font.BOLD)));
                info.AddCell(PdfGenerator.Cell(order.Id_Order.ToString(), PdfGenerator.F(11)));

                info.AddCell(PdfGenerator.Cell("Datum:", PdfGenerator.F(11, Font.BOLD)));
                info.AddCell(PdfGenerator.Cell(order.Date.ToString("yyyy-MM-dd"), PdfGenerator.F(11)));

                info.AddCell(PdfGenerator.Cell("Status:", PdfGenerator.F(11, Font.BOLD)));
                info.AddCell(PdfGenerator.Cell(order.OrderStatu?.Name ?? "", PdfGenerator.F(11)));

                info.AddCell(PdfGenerator.Cell("Obradio:", PdfGenerator.F(11, Font.BOLD)));
                info.AddCell(PdfGenerator.Cell(order.User?.ToString() ?? "", PdfGenerator.F(11)));

                doc.Add(info);
                doc.Add(new Paragraph(" ", PdfGenerator.F(10)));

                var t = PdfGenerator.Table(1.5f, 5f, 2f, 2f, 2.2f);
                t.AddCell(PdfGenerator.Cell("Wine ID", PdfGenerator.F(11, Font.BOLD), header: true));
                t.AddCell(PdfGenerator.Cell("Vino", PdfGenerator.F(11, Font.BOLD), header: true));
                t.AddCell(PdfGenerator.Cell("Količina", PdfGenerator.F(11, Font.BOLD), Element.ALIGN_RIGHT, header: true));
                t.AddCell(PdfGenerator.Cell("Cijena", PdfGenerator.F(11, Font.BOLD), Element.ALIGN_RIGHT, header: true));
                t.AddCell(PdfGenerator.Cell("Iznos", PdfGenerator.F(11, Font.BOLD), Element.ALIGN_RIGHT, header: true));

                decimal total = 0m;

                foreach (var it in items)
                {
                    var wine = it.Wine;
                    decimal price = wine?.Price ?? 0; 
                    decimal line = price * it.Quantity;
                    total += line;

                    string wineLabel = wine != null
                        ? $"{wine.Name} ({wine.Sort}, {wine.VintageYear})"
                        : "(vino nije učitano)";

                    t.AddCell(PdfGenerator.Cell(it.Id_Wine.ToString(), PdfGenerator.F(10)));
                    t.AddCell(PdfGenerator.Cell(wineLabel, PdfGenerator.F(10)));
                    t.AddCell(PdfGenerator.Cell(it.Quantity.ToString(), PdfGenerator.F(10), Element.ALIGN_RIGHT));
                    t.AddCell(PdfGenerator.Cell(price.ToString("0.00"), PdfGenerator.F(10), Element.ALIGN_RIGHT));
                    t.AddCell(PdfGenerator.Cell(line.ToString("0.00"), PdfGenerator.F(10), Element.ALIGN_RIGHT));
                }

                doc.Add(t);
                doc.Add(new Paragraph(" ", PdfGenerator.F(10)));

                var totalP = new Paragraph($"UKUPNO: {total:0.00}", PdfGenerator.F(12, Font.BOLD))
                {
                    Alignment = Element.ALIGN_RIGHT
                };
                doc.Add(totalP);
            });

            return path;
        }

        public string ExportDeliveryNotePdf(DeliveryNote dn, Order order, IEnumerable<OrderItem> items, string outputDir)
        {
            string fileName = $"DeliveryNote_{dn.Id_DeliveryNote}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
            string path = Path.Combine(outputDir, fileName);

            PdfGenerator.SavePdf(path, doc =>
            {
                var title = new Paragraph("ViniQ - Otpremnica", PdfGenerator.F(18, Font.BOLD))
                {
                    Alignment = Element.ALIGN_CENTER
                };
                doc.Add(title);
                doc.Add(new Paragraph(" ", PdfGenerator.F(10)));

                var info = PdfGenerator.Table(1, 2);
                info.AddCell(PdfGenerator.Cell("Oznaka:", PdfGenerator.F(11, Font.BOLD)));
                info.AddCell(PdfGenerator.Cell(dn.Name, PdfGenerator.F(11)));

                info.AddCell(PdfGenerator.Cell("Datum:", PdfGenerator.F(11, Font.BOLD)));
                info.AddCell(PdfGenerator.Cell(dn.Date.ToString("yyyy-MM-dd"), PdfGenerator.F(11)));

                info.AddCell(PdfGenerator.Cell("Narudžba:", PdfGenerator.F(11, Font.BOLD)));
                info.AddCell(PdfGenerator.Cell(order.Id_Order.ToString(), PdfGenerator.F(11)));

                info.AddCell(PdfGenerator.Cell("Kupac:", PdfGenerator.F(11, iTextSharp.text.Font.BOLD)));
                info.AddCell(PdfGenerator.Cell($"{order.User?.FirstName} {order.User?.LastName}", PdfGenerator.F(11)));

                info.AddCell(PdfGenerator.Cell("Adresa:", PdfGenerator.F(11, iTextSharp.text.Font.BOLD)));
                info.AddCell(PdfGenerator.Cell(order.User?.Adresa ?? "-", PdfGenerator.F(11)));

                doc.Add(info);
                doc.Add(new Paragraph(" ", PdfGenerator.F(10)));

                var t = PdfGenerator.Table(5.5f, 1.5f);
                t.AddCell(PdfGenerator.Cell("Vino", PdfGenerator.F(11, Font.BOLD), header: true));
                t.AddCell(PdfGenerator.Cell("Količina", PdfGenerator.F(11, Font.BOLD), Element.ALIGN_RIGHT, header: true));

                foreach (var it in items)
                {
                    var wine = it.Wine;
                    string wineLabel = wine != null
                        ? $"{wine.Name} ({wine.Sort}, {wine.VintageYear})"
                        : it.Id_Wine.ToString();

                    t.AddCell(PdfGenerator.Cell(wineLabel, PdfGenerator.F(10)));
                    t.AddCell(PdfGenerator.Cell(it.Quantity.ToString(), PdfGenerator.F(10), Element.ALIGN_RIGHT));
                }

                doc.Add(t);
            });

            return path;
        }

        
    }
}