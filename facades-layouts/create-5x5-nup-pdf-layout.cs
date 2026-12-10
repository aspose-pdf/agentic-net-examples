// Create 5x5 N-up PDF Layout
//
// Demonstrates how to generate a 5‑by‑5 N‑up PDF using Aspose.Pdf.Facades.PdfFileEditor to place 25
// original pages on each output page.
//
// Aspose.PDF for .NET 26.11.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "large.pdf";
        const string outputPath = "nup_5x5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, so we instantiate it directly.
        PdfFileEditor editor = new PdfFileEditor();

        // Create a 5‑by‑5 N‑up layout (5 rows, 5 columns).
        // MakeNUp(string inputFile, string outputFile, int rows, int columns)
        editor.MakeNUp(inputPath, outputPath, 5, 5);

        Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
    }
}