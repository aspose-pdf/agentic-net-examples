// Remove a Form Field from a PDF using FormEditor
//
// Demonstrates how to load a PDF, bind it to Aspose.Pdf.Facades.FormEditor, remove a specific form
// field, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "source.pdf";
        const string outputPath = "removed4.pdf";
        const string fieldName  = "Phone";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so it is not wrapped in a using block.
        FormEditor editor = new FormEditor();

        // Load the PDF document.
        editor.BindPdf(inputPath);

        // Remove the specified form field.
        editor.RemoveField(fieldName);

        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Field '{fieldName}' removed. Saved to '{outputPath}'.");
    }
}