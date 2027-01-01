// Create Booklet PDF with A5 Page Size
//
// Demonstrates how to generate a booklet version of an existing PDF using Aspose.Pdf's
// PdfFileEditor with A5 page size.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "booklet_A5.pdf";

        // Verify the source PDF exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, so we instantiate it directly.
        PdfFileEditor editor = new PdfFileEditor();

        // Create a booklet version of the PDF with A5 page size.
        editor.MakeBooklet(inputPath, outputPath, PageSize.A5);

        Console.WriteLine($"Booklet created successfully: {outputPath}");
    }
}