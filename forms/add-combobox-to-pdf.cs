// Add ComboBox Form Field to PDF
//
// Demonstrates how to create a PDF document, add a ComboBox form field with region options, set a
// default selection, and save the file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "RegionCombo.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // A newly instantiated Document may not contain any pages.
            // Add a page first (1‑based indexing is used throughout Aspose.Pdf).
            Page page = doc.Pages.Add();

            // Define the rectangle where the combo box will appear (coordinates are in points)
            var rect = new Aspose.Pdf.Rectangle(100, 700, 250, 730);

            // Create the combo box field and set its name
            var combo = new ComboBoxField(page, rect)
            {
                PartialName = "Region"
            };

            // Add the selectable options – use AddOption, not an Items collection
            combo.AddOption("North");
            combo.AddOption("South");
            combo.AddOption("East");
            combo.AddOption("West");

            // Pre‑select the default value (East). You can also use combo.Selected = 3 (1‑based index)
            combo.Value = "East";

            // Register the field with the document's AcroForm (required for proper form handling)
            doc.Form.Add(combo, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with combo box saved to '{outputPath}'.");
    }
}
