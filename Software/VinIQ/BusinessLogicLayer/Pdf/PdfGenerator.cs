using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Pdf
{
    public static class PdfGenerator
    {
        private static BaseFont GetBaseFont()
        {
            var fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            return BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
        }

        public static Font F(float size, int style = Font.NORMAL)
        {
            return new Font(GetBaseFont(), size, style);
        }

        public static void SavePdf(string filePath, Action<Document> build)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                var doc = new Document(PageSize.A4, 36, 36, 36, 36);
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                build(doc);

                doc.Close();
            }
        }

        public static PdfPTable Table(params float[] widths)
        {
            var t = new PdfPTable(widths.Length) { WidthPercentage = 100 };
            t.SetWidths(widths);
            return t;
        }

        public static PdfPCell Cell(string text, Font font, int align = Element.ALIGN_LEFT, bool header = false)
        {
            var c = new PdfPCell(new Phrase(text ?? "", font))
            {
                HorizontalAlignment = align,
                Padding = 6,
                BackgroundColor = header ? new BaseColor(230, 230, 230) : BaseColor.WHITE
            };
            return c;
        }
    }
}
