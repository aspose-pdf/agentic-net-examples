// Set ListBox Selection and Tooltip in PDF Form
//
// Demonstrates loading a PDF, locating a ListBox form field, setting its selected item, adding a
// tooltip via the AlternateName property, and saving the updated document.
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
        const string inputPath = "Settings.pdf";
        const string outputPath = "SettingsOptionsUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Retrieve the ListBox field named "Options"
            if (doc.Form["Options"] is ListBoxField listBox)
            {
                // Set the selected item – ListBoxField uses 1‑based indices via SelectedItems
                // Zero‑based index 3 corresponds to 1‑based value 4
                listBox.SelectedItems = new[] { 4 };

                // Add a tooltip using the AlternateName property
                listBox.AlternateName = "Select your preferred option";

                // Save the updated PDF
                doc.Save(outputPath);
                Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
            }
            else
            {
                Console.Error.WriteLine("ListBox field 'Options' not found.");
            }
        }
    }
}
