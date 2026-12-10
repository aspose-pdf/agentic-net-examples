// Create PDF with Grouped Checkboxes
//
// Shows how to generate a PDF, add two checkbox fields (OptionA and OptionB), set OptionA as
// checked, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Output file path
        const string outputPath = "GroupedCheck2.pdf";

        // Ensure the output directory exists (optional)
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Create the first checkbox (OptionA) and mark it as checked
            // Use fully qualified Rectangle to avoid ambiguity with System.Drawing
            CheckboxField optionA = new CheckboxField(page, new Aspose.Pdf.Rectangle(100, 700, 120, 720))
            {
                PartialName = "OptionA",   // field name
                ExportValue = "OptionA",   // value when checked
                Checked = true             // this box is checked
            };

            // Create the second checkbox (OptionB) and leave it unchecked
            CheckboxField optionB = new CheckboxField(page, new Aspose.Pdf.Rectangle(100, 650, 120, 670))
            {
                PartialName = "OptionB",
                ExportValue = "OptionB",
                Checked = false
            };

            // Add the checkboxes to the document's form collection
            doc.Form.Add(optionA);
            doc.Form.Add(optionB);

            // Save the PDF; Document.Save(string) writes a PDF regardless of extension
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with grouped checkboxes saved to '{outputPath}'.");
    }
}