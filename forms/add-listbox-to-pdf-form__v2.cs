// Add ListBox to PDF Form
//
// Shows how to create a PDF, insert a ListBox form field with options, set a default selection, and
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
        const string outputPath = "ProductList.pdf";

        using (Document doc = new Document())
        {
            // Add a blank page to host the list box
            Page page = doc.Pages.Add();

            // Define the rectangle where the ListBox will appear (llx, lly, urx, ury)
            var rect = new Aspose.Pdf.Rectangle(100, 600, 300, 650);

            // Create the ListBox form field
            var listBox = new ListBoxField(page, rect)
            {
                PartialName = "Products"
            };

            // Add options – export value is the same as the display text in this case
            listBox.AddOption("Laptop");
            listBox.AddOption("Tablet");
            listBox.AddOption("Phone");

            // Select the first option (indices are 1‑based). Use the 'Selected' property for single‑selection list boxes.
            listBox.Selected = 1;

            // Add the field to the document's AcroForm on page 1
            doc.Form.Add(listBox, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with ListBox saved to '{outputPath}'.");
    }
}
