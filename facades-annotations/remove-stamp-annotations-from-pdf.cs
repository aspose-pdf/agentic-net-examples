// Remove Stamp Annotations from a PDF
//
// Demonstrates how to load a PDF with PdfAnnotationEditor, delete all stamp annotations, and save
// the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "agenda.pdf";
        const string outputPath = "StampsRemoved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfAnnotationEditor does NOT implement IDisposable, so no using block.
            PdfAnnotationEditor editor = new PdfAnnotationEditor();

            // Load the PDF to be edited.
            editor.BindPdf(inputPath);

            // Remove all stamp annotations.
            editor.DeleteAnnotations("Stamp");

            // Save the modified PDF.
            editor.Save(outputPath);

            Console.WriteLine($"Stamp annotations removed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}