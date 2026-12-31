// Set Maximum Character Limit for PDF Form Field
//
// Shows how to load a PDF with FormEditor, apply a 10‑character limit to the "ID" form field, and
// save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "registration.pdf";
        const string outputPath = "limited_id.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF into FormEditor
            FormEditor formEditor = new FormEditor();
            formEditor.BindPdf(inputPath);

            // Set a maximum of 10 characters for the field named "ID"
            formEditor.SetFieldLimit("ID", 10);

            // Save the modified PDF
            formEditor.Save(outputPath);
            Console.WriteLine($"PDF saved with field limit to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}