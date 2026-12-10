// Create PDF with Size ComboBox and Preselect Large
//
// Demonstrates how to generate a PDF, add a ComboBox form field named 'Size' with options Small,
// Medium, Large, pre‑select the Large option, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "SizeSelection.pdf";

        // Create a new PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document())
        {
            // Add a page to host the ComboBox.
            Page page = doc.Pages.Add();

            // Define the rectangle where the ComboBox will appear (llx, lly, urx, ury).
            var comboRect = new Aspose.Pdf.Rectangle(100, 700, 200, 730);

            // Create the ComboBox form field (canonical type name).
            var sizeCombo = new ComboBoxField(page, comboRect)
            {
                PartialName = "Size" // Field name.
            };

            // Add items to the ComboBox using AddOption (export value = display name).
            sizeCombo.AddOption("Small");
            sizeCombo.AddOption("Medium");
            sizeCombo.AddOption("Large");

            // Select the third item ("Large"). Indexing is 1‑based for ComboBoxField.
            sizeCombo.Selected = 3;

            // Add the ComboBox to the document's form collection (page number = 1).
            doc.Form.Add(sizeCombo, 1);

            // Save the PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with ComboBox saved to '{outputPath}'.");
    }
}
