// Create 3×2 N-up PDF on A5 Pages
//
// Demonstrates using Aspose.Pdf.Facades.PdfFileEditor to generate a 3‑by‑2 N‑up layout on A5‑sized
// pages from an existing PDF document.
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
        const string inputPath  = "documentA.pdf";
        const string outputPath = "nup_3x2_A5.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, so we instantiate it directly
        PdfFileEditor editor = new PdfFileEditor();

        // Create a 3×2 N‑up layout on A5 pages.
        // Parameters: source file, destination file, rows, columns, page size.
        editor.MakeNUp(inputPath, outputPath, 3, 2, PageSize.A5);

        Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
    }
}