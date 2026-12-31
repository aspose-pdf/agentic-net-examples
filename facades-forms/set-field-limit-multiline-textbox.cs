// Set Maximum Character Limit for Multiline Textbox in PDF Form
//
// Demonstrates loading a PDF, applying a 200‑character limit to a multiline textbox form field
// using FormEditor.SetFieldLimit, and saving the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName = "Comments"; // name of the multiline textbox field

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create a FormEditor instance (does not implement IDisposable)
        FormEditor formEditor = new FormEditor();

        // Load the PDF into the editor
        formEditor.BindPdf(inputPath);

        // Set the maximum character limit for the specified field to 200
        formEditor.SetFieldLimit(fieldName, 200);

        // Save the updated PDF
        formEditor.Save(outputPath);

        Console.WriteLine($"PDF saved with field limit applied: {outputPath}");
    }
}