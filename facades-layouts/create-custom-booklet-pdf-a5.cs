// Create Custom Booklet PDF with A5 Page Size
//
// Demonstrates how to use PdfFileEditor to generate a booklet PDF with a custom page order and A5
// page size.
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
        const string sourcePath = "source.pdf";
        const string outputPath = "booklet_custom.pdf";

        // Verify source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Custom page order for the booklet (example values)
        int[] leftPages  = new int[] { 2, 4, 6, 8 };
        int[] rightPages = new int[] { 1, 3, 5, 7 };

        // PdfFileEditor does NOT implement IDisposable, so no using block is needed
        PdfFileEditor editor = new PdfFileEditor();

        // Create booklet with A5 page size and the specified left/right page arrays
        editor.MakeBooklet(sourcePath, outputPath, PageSize.A5, leftPages, rightPages);

        Console.WriteLine($"Booklet created successfully: {outputPath}");
    }
}