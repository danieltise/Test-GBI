using System;
using Newtonsoft.Json;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Project.MORe.Models;
using iText.Kernel.Geom;

namespace Project.MORe
{
    public class PDFReader
    {
        public static void RemoveUnusedKeys(Dictionary<string, string> data)
        {
            if (data.Count >= 2)
            {
                var keysToRemove = data.Keys.Skip(data.Count - 2).ToList();
                foreach (var key in keysToRemove)
                {
                    data.Remove(key);
                }
            }
        }

        public static void ConvertJsontoPDF(string jsonName)
        {
            string jsonFilePath = JsonExtractor.GetJsonFilePath(jsonName);

            var dllDir = System.IO.Path.GetDirectoryName(typeof(CustomerDataModel).Assembly.Location)
                         ?? throw new InvalidOperationException("Assembly directory could not be determined.");

            string initialPDFPath = System.IO.Path.Combine(dllDir, "../../../UploadDocuments/RobotPDF.pdf");
            string outputPdfPath = System.IO.Path.GetFullPath(initialPDFPath);

            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(outputPdfPath)!);

            string jsonContent = File.ReadAllText(jsonFilePath);

            var json = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonContent)
                       ?? throw new InvalidOperationException($"JSON file '{jsonFilePath}' could not be deserialized.");

            RemoveUnusedKeys(json);

            using var writer = new PdfWriter(outputPdfPath);
            using var pdf = new PdfDocument(writer);
            pdf.SetDefaultPageSize(PageSize.A4);
            using var document = new iText.Layout.Document(pdf);

            document.SetMargins(topMargin: 36, rightMargin: 36, bottomMargin: 36, leftMargin: 36);

            var table = new Table(UnitValue.CreatePercentArray(new float[] { 1f, 2.5f }))
                .UseAllAvailableWidth();

            float padding = 6f;
            foreach (var kv in json)
            {
                var cell1 = new Cell()
                    .Add(new Paragraph(kv.Key ?? string.Empty).SetFontSize(9))
                    .SetTextAlignment(TextAlignment.LEFT)
                    .SetPadding(padding);

                var cell2 = new Cell()
                    .Add(new Paragraph(kv.Value ?? string.Empty).SetFontSize(9))
                    .SetTextAlignment(TextAlignment.LEFT)
                    .SetPadding(padding);

                table.AddCell(cell1);
                table.AddCell(cell2);
            }

            document.Add(table);
        }
    }
}
