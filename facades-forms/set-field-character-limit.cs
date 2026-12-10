// Set Maximum Character Limit for a PDF Form Field
//
// Shows how to open a PDF form, limit the number of characters allowed in a specific text field
// using FormEditor, and save the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "survey.pdf";
        const string outputPath = "limited.pdf";
        const string fieldName = "comment"; // name of the form field to limit

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor works directly on PDF files; it implements IDisposable, so use a using block.
        using (FormEditor editor = new FormEditor())
        {
            // Load the PDF into the editor.
            editor.BindPdf(inputPath);

            // Set the maximum number of characters allowed in the specified field.
            // The correct FormEditor method is SetFieldLimit(name, maxLength).
            editor.SetFieldLimit(fieldName, 50);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Limited PDF saved to '{outputPath}'.");
    }
}
