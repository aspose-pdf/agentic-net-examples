// Copy Date Field from Template PDF to Another PDF
//
// Demonstrates how to bind a source PDF with FormEditor, copy an outer form field named "Date" from
// a template PDF onto page 2, and save the resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath   = "source.pdf";
        const string templatePath = "template.pdf";
        const string outputPath   = "dated.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template file not found: {templatePath}");
            return;
        }

        try
        {
            // FormEditor does not implement IDisposable; instantiate directly.
            FormEditor editor = new FormEditor();

            // Bind the source PDF to the editor.
            editor.BindPdf(sourcePath);

            // Copy the outer field named "Date" from the template PDF to page 2.
            // Use CopyOuterField (there is no CopyField method).
            editor.CopyOuterField(templatePath, "Date", 2);

            // Save the resulting PDF.
            editor.Save(outputPath);

            Console.WriteLine($"Dated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
