// Set ListBox Selected Item and Tooltip in PDF Form
//
// Demonstrates loading a PDF, locating a ListBox form field, selecting an item by index, adding a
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
        const string inputPath = "Survey.pdf";
        const string outputPath = "SurveyOptionsUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Ensure the field exists
            if (!doc.Form.HasField("Options"))
            {
                Console.Error.WriteLine("ListBox field 'Options' not found.");
                return;
            }

            // Retrieve the ListBox field named "Options"
            ListBoxField listBox = doc.Form["Options"] as ListBoxField;
            if (listBox == null)
            {
                Console.Error.WriteLine("Field 'Options' is not a ListBox.");
                return;
            }

            // Set the selected index to 2 (third item, zero‑based).
            // ListBoxField uses 1‑based indices via the SelectedItems property.
            listBox.SelectedItems = new[] { 3 };

            // Add a tooltip using the AlternateName property
            listBox.AlternateName = "Select your preferred option";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
