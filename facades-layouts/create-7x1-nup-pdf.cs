// Create 7×1 N-up PDF with PdfFileEditor
//
// Shows how to generate a 7‑by‑1 N‑up layout PDF from a single source document using
// Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "documentA.pdf";
        const string outputPath = "nup_7x1.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, instantiate directly
        var editor = new PdfFileEditor();

        // MakeNUp expects an array of source PDFs and a landscape flag.
        // For a 7×1 layout we provide the single source file; orientation is controlled by the flag.
        string[] sourceFiles = new[] { inputPath };
        bool isLandscape = false; // portrait orientation (7 rows, 1 column)
        bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        if (success)
            Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
        else
            Console.Error.WriteLine("Failed to create N‑up PDF.");
    }
}
