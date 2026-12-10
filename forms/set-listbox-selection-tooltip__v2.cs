// Set ListBox Selection and Tooltip in PDF Form
//
// Loads a PDF, accesses a ListBox form field, selects an item, sets a tooltip via the AlternateName
// property, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "ListTemplate.pdf";
        const string outputPath = "ListUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Retrieve the ListBox field named "Items"
        if (doc.Form["Items"] is ListBoxField listBox)
        {
            // Select the second item (1‑based index)
            listBox.SelectedItems = new[] { 2 };

            // Set tooltip via AlternateName property
            listBox.AlternateName = "Select an item from the list";
        }
        else
        {
            Console.Error.WriteLine("ListBox field 'Items' not found.");
            return;
        }

        // Save the updated PDF
        doc.Save(outputPath);
        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}