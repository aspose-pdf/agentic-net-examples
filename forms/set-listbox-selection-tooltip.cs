// Set ListBox Selection and Tooltip in PDF Form
//
// Loads a PDF, finds a ListBox form field, sets its selected item, adds a tooltip via the
// AlternateName property, and saves the updated document.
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
        const string inputPath = "ProductSelection.pdf";
        const string outputPath = "ProductSelectionUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Ensure the form and the specific field exist
            if (doc.Form != null && doc.Form["Products"] != null)
            {
                // Cast the field to a ListBoxField
                if (doc.Form["Products"] is ListBoxField listBox)
                {
                    // Set the selected item (1‑based index). Index 2 selects the second entry.
                    listBox.SelectedItems = new[] { 2 };

                    // Add a tooltip using the AlternateName property
                    listBox.AlternateName = "Select a product from the list";
                }
                else
                {
                    Console.Error.WriteLine("Field 'Products' is not a ListBox.");
                }
            }
            else
            {
                Console.Error.WriteLine("ListBox field 'Products' not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
