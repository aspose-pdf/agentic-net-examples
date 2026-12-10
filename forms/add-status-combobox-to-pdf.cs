// Add Status ComboBox Form Field to PDF
//
// Demonstrates how to create a PDF document, add a ComboBox form field with predefined options, set
// a default selection, and save the file using Aspose.PDF for .NET.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "StatusCombo.pdf";

        // Create a new PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document())
        {
            // Add a blank page to host the form field.
            Page page = doc.Pages.Add();

            // Define the rectangle where the combo box will appear (llx, lly, urx, ury).
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 250, 730);

            // Create the combo box field on the page.
            ComboBoxField combo = new ComboBoxField(page, rect)
            {
                PartialName = "Status" // Field name
            };

            // Add the selectable items using AddOption (export value = display name).
            combo.AddOption("Open");
            combo.AddOption("Closed");
            combo.AddOption("Pending");

            // Set the default selected item (1‑based index).
            combo.Selected = 1; // selects "Open"

            // Attach the field to the first page of the document.
            doc.Form.Add(combo, 1);

            // Save the PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with combo box saved to '{outputPath}'.");
    }
}
