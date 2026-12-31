// Remove a Form Field from a PDF using FormEditor
//
// Shows how to load a PDF with FormEditor, delete a specific form field, and save the modified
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
        const string inputPath  = "source.pdf";
        const string outputPath = "removed2.pdf";
        const string fieldName  = "LastName";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor does not implement IDisposable, so a using block is optional.
            FormEditor editor = new FormEditor();

            // Load the PDF into the editor.
            editor.BindPdf(inputPath);

            // Remove the specified form field using the correct method name.
            editor.RemoveField(fieldName);

            // Save the modified PDF.
            editor.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
