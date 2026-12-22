// Delete Text Markup Annotations from PDF
//
// Demonstrates how to load a PDF with PdfAnnotationEditor, remove all text markup annotations, and
// save the cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "report2021.pdf";
        const string outputPath = "CleanMarkup.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfAnnotationEditor does not implement IDisposable, so no using block.
            PdfAnnotationEditor editor = new PdfAnnotationEditor();

            // Load the PDF document.
            editor.BindPdf(inputPath);

            // Remove all text markup annotations.
            editor.DeleteAnnotations("TextMarkup");

            // Save the cleaned PDF.
            editor.Save(outputPath);

            Console.WriteLine($"Clean PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}