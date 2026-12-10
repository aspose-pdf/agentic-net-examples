// Flatten All Form Fields in a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, flattening each form field so it becomes part of the
// page content, and saving the resulting document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "FullyFlattenedFormFields.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Flatten each form field to make it part of the page content
            foreach (var field in doc.Form)
            {
                field.Flatten();
            }

            // Save the resulting PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}