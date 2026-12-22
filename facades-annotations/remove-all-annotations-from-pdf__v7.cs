// Remove All Annotations from PDF using PdfAnnotationEditor
//
// Shows how to load a PDF, delete every annotation with PdfAnnotationEditor, and save the cleaned
// document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPath}");
            return;
        }

        try
        {
            // PdfAnnotationEditor does not implement IDisposable, so we instantiate it directly.
            var editor = new PdfAnnotationEditor();

            // Load the PDF into the editor.
            editor.BindPdf(inputPath);

            // Remove every annotation from the document.
            editor.DeleteAnnotations(); // correct method – there is no DeleteAllAnnotations()

            // Save the cleaned PDF.
            editor.Save(outputPath);
            editor.Close(); // release resources held by the editor

            Console.WriteLine($"All annotations removed. Clean PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
