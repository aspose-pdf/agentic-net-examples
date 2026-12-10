// Add ListBox Form Field to PDF
//
// Demonstrates how to create a PDF, add a ListBox form field with options, select an item, and save
// the document using Aspose.Pdf for .NET.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "ColorsList.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Define the rectangle for the ListBox (lower‑left X/Y, upper‑right X/Y)
            Rectangle rect = new Rectangle(100, 500, 200, 600);

            // Create the ListBox form field on the page
            ListBoxField colorsListBox = new ListBoxField(page, rect)
            {
                PartialName = "Colors"   // Field name
            };

            // Add items to the ListBox using AddOption (export value = display name)
            colorsListBox.AddOption("Red");
            colorsListBox.AddOption("Green");
            colorsListBox.AddOption("Blue");

            // Enable multi‑select (required to use SelectedItems) and select the third item (index 2 → 1‑based index 3)
            colorsListBox.MultiSelect = true;
            colorsListBox.SelectedItems = new[] { 3 };

            // Add the ListBox to the document's form collection (page number is optional)
            doc.Form.Add(colorsListBox, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with ListBox saved to '{outputPath}'.");
    }
}
