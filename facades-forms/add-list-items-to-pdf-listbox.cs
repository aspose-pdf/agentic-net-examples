// Add List Items to a PDF ListBox using FormEditor
//
// Shows how to load a PDF form, add multiple options to an existing ListBox field named "Quality",
// and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "feedback_form_v1.pdf";
        const string outputPath = "quality_options.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF and create a FormEditor to manipulate form fields
        using (FormEditor formEditor = new FormEditor())
        {
            formEditor.BindPdf(inputPath);

            // Items to add to the ListBox named "Quality"
            string[] items = { "Good", "Average", "Poor" };

            foreach (string item in items)
            {
                // Use AddListItem (the correct FormEditor method) to add options to an existing ListBox
                formEditor.AddListItem("Quality", item);
            }

            // Save the updated PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}
