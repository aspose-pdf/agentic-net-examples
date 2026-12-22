// Delete Stamp Annotations from PDF using PdfAnnotationEditor
//
// Demonstrates how to bind a PDF with PdfAnnotationEditor, remove all stamp annotations, and save
// the cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "draft_v2.pdf";
        const string outputPath = "NoStamps.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Create the annotation editor (does not implement IDisposable)
            var editor = new PdfAnnotationEditor();

            // Load the PDF to be edited
            editor.BindPdf(inputPath);

            // Remove all stamp annotations – DeleteAnnotations expects the annotation type name as a string
            editor.DeleteAnnotations("Stamp");

            // Save the resulting PDF without stamps
            editor.Save(outputPath);

            Console.WriteLine($"Stamps removed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
