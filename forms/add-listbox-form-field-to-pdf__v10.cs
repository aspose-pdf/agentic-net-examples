// Add ListBox Form Field to PDF and Preselect an Item
//
// Demonstrates how to create a PDF, insert a ListBox form field with options, set a default
// selected item, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "ProductList2.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (required to host the form field)
            Page page = doc.Pages.Add();

            // Define the rectangle for the ListBox (llx, lly, urx, ury)
            var rect = new Aspose.Pdf.Rectangle(100, 600, 250, 650);

            // Create the ListBox form field
            var listBox = new ListBoxField(page, rect)
            {
                PartialName = "Products" // Field name
            };

            // Add options – use AddOption (export value = display name when only one argument is supplied)
            listBox.AddOption("A");
            listBox.AddOption("B");
            listBox.AddOption("C");

            // Select the second item (index 1 in zero‑based terms). ListBox uses 1‑based indexing for the Selected property.
            listBox.Selected = 2; // selects "B"

            // Add the ListBox to the document's form collection (page index is 1‑based)
            doc.Form.Add(listBox, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with ListBox saved to '{outputPath}'.");
    }
}
