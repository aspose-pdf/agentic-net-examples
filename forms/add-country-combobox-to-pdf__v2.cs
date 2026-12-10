// Add Country ComboBox to PDF
//
// Demonstrates how to create a PDF document, add a ComboBox form field with country options, set a
// default selection, and save the file using Aspose.Pdf.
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
        const string outputPath = "CountryCombo.pdf";

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page to host the combo box
            Page page = doc.Pages.Add();

            // Define the rectangle where the combo box will appear (llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 600, 250, 630);

            // Create the combo box form field
            ComboBoxField countryCombo = new ComboBoxField(page, rect)
            {
                PartialName = "Country"
            };

            // Populate the list of options – Options property is read‑only, use AddOption()
            countryCombo.AddOption("USA");
            countryCombo.AddOption("UK");
            countryCombo.AddOption("Australia");

            // Set the default selected item (index is 1‑based). "UK" is the second entry.
            countryCombo.Selected = 2;

            // Add the field to the document's AcroForm collection (page number is 1‑based)
            doc.Form.Add(countryCombo, doc.Pages.Count);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with combo box saved to '{outputPath}'.");
    }
}
