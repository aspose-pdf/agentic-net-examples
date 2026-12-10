// Add ListBox Form Field to PDF and Set Selected Item
//
// Demonstrates how to create a PDF, add a ListBox form field with multiple language options, select
// a default item, and save the document using Aspose.Pdf for .NET.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "LanguageChoices.pdf";

        // Create a new PDF document and add a blank page
        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Define the rectangle for the ListBox (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 300, 550);

            // Create the ListBox form field on the page
            ListBoxField listBox = new ListBoxField(page, rect)
            {
                PartialName = "Languages"
            };

            // Add items to the ListBox using AddOption (export value = display name)
            listBox.AddOption("English");
            listBox.AddOption("German");
            listBox.AddOption("Japanese");

            // Select the second item (German). Options are 1‑based, so index 2.
            listBox.Selected = 2; // Use Selected for single‑selection ListBox

            // Add the ListBox to the document's form collection
            doc.Form.Add(listBox);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
