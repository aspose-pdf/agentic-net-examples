// Set ListBox Selection and Tooltip in PDF Form
//
// Loads a PDF form, selects the first item of a ListBox field, assigns a tooltip via the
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
        const string inputPath  = "FormI.pdf";
        const string outputPath = "FormIUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document containing the form
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the ListBox field named "Choices"
            if (doc.Form["Choices"] is ListBoxField listBox)
            {
                // Select the first item (index 1 – Aspose uses 1‑based indices)
                listBox.SelectedItems = new[] { 1 };

                // Set a tooltip using the AlternateName property
                listBox.AlternateName = "Select an option from the list";
            }
            else
            {
                Console.Error.WriteLine("ListBox field 'Choices' not found.");
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated form saved to '{outputPath}'.");
    }
}
