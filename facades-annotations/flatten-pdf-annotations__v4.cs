// Flatten PDF Annotations
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfAnnotationEditor to flatten all annotations in a
// PDF so they become part of the page content and then save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "flattened.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfAnnotationEditor provides the flattening functionality.
            using (var editor = new PdfAnnotationEditor())
            {
                // Bind the source PDF.
                editor.BindPdf(inputPath);

                // Flatten all annotations so they become part of the page content.
                editor.FlatteningAnnotations();

                // Save the result.
                editor.Save(outputPath);
            }

            Console.WriteLine($"Annotations flattened and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
