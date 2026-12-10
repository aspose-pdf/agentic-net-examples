// Add ListBox Form Field to PDF and Select an Item
//
// Demonstrates how to create a PDF, insert a ListBox form field with options, set a selected entry,
// and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "CityList.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            doc.Pages.Add();

            // Reference to the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Define the rectangle where the ListBox will appear (llx, lly, urx, ury)
            var rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a ListBoxField form field on the page
            var listBox = new ListBoxField(page, rect)
            {
                PartialName = "Cities"
            };

            // Add options to the list box
            listBox.AddOption("Paris");
            listBox.AddOption("London");
            listBox.AddOption("Tokyo");

            // Select "Tokyo" – indices are 1‑based, so the third entry is index 3
            listBox.Selected = 3; // use Selected for single‑selection list boxes

            // Add the ListBoxField to the document's AcroForm (page 1)
            doc.Form.Add(listBox, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
