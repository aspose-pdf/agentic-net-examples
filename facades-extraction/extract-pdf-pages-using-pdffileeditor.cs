// Extract Specific Page Range from PDF
//
// Shows how to extract pages 20 through 30 from an existing PDF using
// Aspose.Pdf.Facades.PdfFileEditor and save the result as a new file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "input.pdf";
        const string outputPath = "mid_section.pdf";
        const int startPage = 20; // inclusive
        const int endPage   = 30; // inclusive

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable; instantiate normally.
        PdfFileEditor editor = new PdfFileEditor();

        // Correct argument order for Extract: source, startPage, endPage, destination.
        editor.Extract(sourcePath, startPage, endPage, outputPath);

        Console.WriteLine($"Pages {startPage}-{endPage} extracted to '{outputPath}'.");
    }
}
