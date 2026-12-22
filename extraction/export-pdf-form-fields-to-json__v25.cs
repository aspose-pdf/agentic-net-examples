// Export PDF Form Fields to JSON
//
// Demonstrates creating a sample PDF with a form field (if needed) and exporting all form fields to
// a JSON file saved in an "Exports" subfolder.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";

        // ------------------------------------------------------------
        // Ensure a source PDF with at least one form field exists.
        // ------------------------------------------------------------
        if (!File.Exists(inputPdfPath))
        {
            using (var doc = new Document())
            {
                // Add a single page.
                var page = doc.Pages.Add();

                // Create a simple text box form field.
                var textBox = new TextBoxField(page, new Rectangle(100, 600, 200, 20))
                {
                    PartialName = "SampleTextBox",
                    Value = "Default value"
                };
                doc.Form.Add(textBox);

                // Save the placeholder PDF.
                doc.Save(inputPdfPath);
            }
        }

        // ------------------------------------------------------------
        // Prepare the "Exports" sub‑folder.
        // ------------------------------------------------------------
        string exportsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Exports");
        Directory.CreateDirectory(exportsFolder);
        string jsonOutputPath = Path.Combine(exportsFolder, "form_fields.json");

        // ------------------------------------------------------------
        // Export all form fields to JSON using the core API.
        // ------------------------------------------------------------
        using (var pdfDoc = new Document(inputPdfPath))
        using (var jsonStream = new FileStream(jsonOutputPath, FileMode.Create, FileAccess.Write))
        {
            pdfDoc.Form.ExportToJson(jsonStream);
        }

        Console.WriteLine($"Form fields have been exported to: {jsonOutputPath}");
    }
}
