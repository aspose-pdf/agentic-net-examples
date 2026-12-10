// Add Country ComboBox to PDF
//
// Demonstrates how to create a PDF document, place a ComboBox form field named "Country" on a page,
// populate it with options, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "CountrySelector.pdf";

        // Create a new PDF document and ensure proper disposal
        using (Document doc = new Document())
        {
            // Add a blank page (form fields need a page to be placed on)
            Page page = doc.Pages.Add();

            // Define the rectangle where the ComboBox will appear (llx, lly, urx, ury)
            var rect = new Rectangle(100, 700, 250, 730);

            // Create the ComboBox form field
            var combo = new ComboBoxField(page, rect);
            combo.PartialName = "Country";   // field name
            combo.Value = "USA";             // default selected value

            // Add the selectable items using AddOption (Options collection is read‑only)
            combo.AddOption("USA");
            combo.AddOption("Canada");
            combo.AddOption("Mexico");

            // Add the ComboBox to the document's form collection (page index is 1‑based)
            doc.Form.Add(combo, 1);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
