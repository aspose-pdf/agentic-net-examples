// Add Language ComboBox to PDF
//
// Demonstrates how to create a PDF document, insert a ComboBox form field with language options,
// set a default selection, and save the file using Aspose.Pdf.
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
        const string outputPath = "LanguageSelect.pdf";

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Define the rectangle for the ComboBox field
            Rectangle rect = new Rectangle(100, 600, 250, 630);

            // Create the ComboBox field
            ComboBoxField languageCombo = new ComboBoxField(page, rect)
            {
                PartialName = "Language"
            };

            // Add options using AddOption (Items property does not exist)
            languageCombo.AddOption("English");
            languageCombo.AddOption("Spanish");
            languageCombo.AddOption("French");

            // Pre‑select Spanish (second option, 1‑based index)
            languageCombo.Selected = 2; // alternatively: languageCombo.Value = "Spanish";

            // Add the field to the document's form collection
            doc.Form.Add(languageCombo);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with language ComboBox saved to '{outputPath}'.");
    }
}
