// Add ListBox Form Field to PDF and Set Default Selection
//
// Demonstrates how to create a PDF, add a ListBox form field with items, select the first item, and
// save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "ColorList2.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page to host the form field
            Page page = doc.Pages.Add();

            // Define the rectangle where the ListBox will appear (llx, lly, urx, ury)
            var rect = new Aspose.Pdf.Rectangle(100, 600, 200, 650);

            // Create the ListBox form field on the page with the name "Colors"
            var listBox = new ListBoxField(page, rect);
            listBox.PartialName = "Colors";

            // Populate the ListBox with items using AddOption (export value = display name)
            listBox.AddOption("Red");
            listBox.AddOption("Green");
            listBox.AddOption("Blue");

            // Add the field to the document's AcroForm (index 1 = first field on the page)
            doc.Form.Add(listBox, 1);

            // Select the first item – use the single‑selection property (1‑based index)
            listBox.Selected = 1; // selects "Red"

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
