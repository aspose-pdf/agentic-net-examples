// Set ListBox Selection and Tooltip in PDF Form
//
// Demonstrates loading a PDF form, selecting an item in a ListBox field, adding a tooltip via the
// AlternateName property, and saving the updated document.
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
        const string inputPath = "FormE.pdf";
        const string outputPath = "FormEUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document that contains the form
        using (Document doc = new Document(inputPath))
        {
            // Access the ListBox field named "List"
            ListBoxField listBox = doc.Form["List"] as ListBoxField;
            if (listBox == null)
            {
                Console.Error.WriteLine("ListBox field 'List' not found.");
                return;
            }

            // Set the selected index to 2 (zero‑based). Aspose uses 1‑based indices for selection.
            listBox.SelectedItems = new int[] { 3 }; // 3 = 2 (zero‑based) + 1

            // Add a tooltip via the AlternateName property
            listBox.AlternateName = "Select an option from the list";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated form saved to '{outputPath}'.");
    }
}
