// Add Priority ComboBox to PDF
//
// Demonstrates how to create a PDF document, add a ComboBox form field named "Priority" with
// options Low, Medium, High, set the default selection, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "PriorityCombo.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a page where the ComboBox will be placed
            Page page = doc.Pages.Add();

            // Define the rectangle (llx, lly, urx, ury) for the ComboBox field
            var rect = new Aspose.Pdf.Rectangle(100, 700, 250, 730);

            // Create the ComboBox form field
            var combo = new ComboBoxField(page, rect);
            combo.PartialName = "Priority";   // field name

            // Add the selectable items (Options collection is read‑only, use AddOption)
            combo.AddOption("Low");
            combo.AddOption("Medium");
            combo.AddOption("High");

            // Set the default selected item – ComboBox uses a 1‑based Selected index
            combo.Selected = 2;   // selects "Medium"

            // Register the field with the document's form collection (page number is 1‑based)
            doc.Form.Add(combo, 1);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
