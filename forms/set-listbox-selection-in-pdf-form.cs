// Set ListBox Selection in PDF Form
//
// Shows how to load a PDF, locate a ListBox form field, set its selected item, and save the updated
// document.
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
        const string inputPath = "Preferences.pdf";
        const string outputPath = "PreferencesUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the ListBox form field named "Languages"
            ListBoxField languagesListBox = doc.Form["Languages"] as ListBoxField;
            if (languagesListBox == null)
            {
                Console.Error.WriteLine("ListBox field 'Languages' not found.");
                return;
            }

            // Set the selected item to the second entry (1‑based index = 2)
            languagesListBox.SelectedItems = new int[] { 2 };

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
