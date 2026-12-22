// Remove Underline Annotations from PDF
//
// Demonstrates how to bind a PDF with PdfAnnotationEditor, delete all underline annotations, and
// save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "handbook_v2.pdf";
        const string outputPath = "UnderlineRemoved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfAnnotationEditor does not implement IDisposable; no using block needed.
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Load the PDF into the editor.
        editor.BindPdf(inputPath);

        // Remove all underline annotations. The DeleteAnnotations overload expects a string
        // representing the annotation type name (e.g., "Underline").
        editor.DeleteAnnotations("Underline");

        // Save the resulting PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Underline annotations removed. Saved to '{outputPath}'.");
    }
}
