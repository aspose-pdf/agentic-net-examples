// Remove All Annotations from a PDF
//
// Demonstrates how to bind a PDF document, delete all its annotations using PdfAnnotationEditor,
// and save the cleaned file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades annotations), compile-tested before publishing.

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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfAnnotationEditor does not implement IDisposable, so we instantiate it directly.
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Bind the source PDF.
        editor.BindPdf(inputPath);

        // Remove all annotations from the document.
        editor.DeleteAnnotations();

        // Save the cleaned PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Annotations removed. Saved to '{outputPath}'.");
    }
}