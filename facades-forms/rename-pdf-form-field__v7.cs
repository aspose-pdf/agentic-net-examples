// Rename PDF Form Field with FormEditor
//
// Demonstrates how to load a PDF, bind it to Aspose.Pdf.Facades.FormEditor, rename an existing form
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
        const string inputPath = "source.pdf";
        const string outputPath = "renamed4.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Create FormEditor and bind it to the source PDF
            FormEditor editor = new FormEditor();
            editor.BindPdf(inputPath);

            // Rename the form field from 'Phone' to 'ContactNumber'
            editor.RenameField("Phone", "ContactNumber");

            // Save the modified PDF
            editor.Save(outputPath);

            Console.WriteLine($"Field renamed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}