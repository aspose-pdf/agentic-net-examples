// Rename PDF Form Field Using FormEditor
//
// Demonstrates loading a PDF with FormEditor, renaming a form field, and saving the modified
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
        const string outputPath = "renamed3.pdf";

        // Verify that the source PDF exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor does not implement IDisposable, so we instantiate it directly.
            FormEditor formEditor = new FormEditor();

            // Load (bind) the PDF file to the editor.
            formEditor.BindPdf(inputPath);

            // Rename the form field from "Email" to "EmailAddress".
            formEditor.RenameField("Email", "EmailAddress");

            // Save the modified PDF to the specified output file.
            formEditor.Save(outputPath);

            Console.WriteLine($"Field renamed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}