// Remove All Annotations from a PDF
//
// Demonstrates how to load a PDF with PdfAnnotationEditor, delete every annotation, and save the
// cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "document.pdf";
        const string outputPath = "Cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfAnnotationEditor does not implement IDisposable, so no using block is needed.
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Load the PDF into the editor.
        editor.BindPdf(inputPath);

        // Delete all annotations from the document.
        editor.DeleteAnnotations();

        // Save the cleaned PDF.
        editor.Save(outputPath);

        Console.WriteLine($"All annotations removed. Cleaned PDF saved as '{outputPath}'.");
    }
}