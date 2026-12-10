// Create A5 Booklet PDF
//
// Demonstrates how to generate a booklet PDF with A5 page size from an existing PDF using
// Aspose.Pdf's PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "source.pdf";
        const string outputPath = "booklet_A5.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
            PdfFileEditor editor = new PdfFileEditor();

            // Create a booklet with A5 page size
            editor.MakeBooklet(inputPath, outputPath, PageSize.A5);

            Console.WriteLine($"Booklet created successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during booklet creation: {ex.Message}");
        }
    }
}