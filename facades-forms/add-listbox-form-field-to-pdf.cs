// Add ListBox Form Field to PDF Page
//
// Demonstrates loading an existing PDF, creating a ListBox form field on page 2, populating it with
// country options, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF document
        Document doc = new Document(inputPath);

        // Define the rectangle for the ListBox on page 2 (llx, lly, urx, ury)
        // Aspose.Pdf.Rectangle expects coordinates: lower‑left X, lower‑left Y, upper‑right X, upper‑right Y
        Rectangle rect = new Rectangle(50, 400, 150, 450);

        // Create the ListBox field on page 2
        ListBoxField listBox = new ListBoxField(doc.Pages[2], rect)
        {
            PartialName = "CountryList"
        };

        // Populate the ListBox items using AddOption (export value = display name)
        string[] countries = { "USA", "Canada", "Mexico", "Germany", "France" };
        foreach (string c in countries)
        {
            listBox.AddOption(c);
        }

        // Select the first item by default – indices are 1‑based
        listBox.SelectedItems = new int[] { 1 };

        // Add the field to the document's form on page 2 (page numbers are 1‑based)
        doc.Form.Add(listBox, 2);

        // Save the modified PDF
        doc.Save(outputPath);

        Console.WriteLine($"ListBox added and saved to '{outputPath}'.");
    }
}
