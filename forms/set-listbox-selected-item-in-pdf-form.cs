// Set ListBox Selected Item in PDF Form
//
// The example loads a PDF document, retrieves the ListBox form field named 'Categories', sets its
// selected item to the fourth entry, and saves the updated PDF.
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
        const string inputPath  = "InventoryForm.pdf";
        const string outputPath = "InventoryUpdated.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the ListBox field named "Categories"
            ListBoxField listBox = doc.Form["Categories"] as ListBoxField;
            if (listBox == null)
            {
                Console.Error.WriteLine("ListBox field 'Categories' not found.");
                return;
            }

            // Set the selected index to 3 (zero‑based) -> 4th item (1‑based for Aspose)
            listBox.SelectedItems = new int[] { 4 };

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
