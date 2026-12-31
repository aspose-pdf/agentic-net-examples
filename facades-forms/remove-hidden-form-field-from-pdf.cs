// Remove Hidden Form Field from PDF
//
// Demonstrates how to load a PDF, remove a hidden form field using FormEditor, and save the updated
// document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName  = "hiddenField"; // name of the hidden form field to remove

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor does not implement IDisposable, so no using block is needed
            FormEditor editor = new FormEditor();
            editor.BindPdf(inputPath);          // Load the PDF
            editor.RemoveField(fieldName);      // Remove the hidden field
            editor.Save(outputPath);            // Save the modified PDF

            Console.WriteLine($"Field '{fieldName}' removed and PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}