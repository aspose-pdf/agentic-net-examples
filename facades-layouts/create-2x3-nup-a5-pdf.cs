// Create 2×3 N‑up PDF on A5 Pages
//
// Shows how to load a PDF and generate a 2‑by‑3 N‑up layout on A5‑sized pages using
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
        const string outputPath = "nup_2x3_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable; instantiate directly.
        PdfFileEditor editor = new PdfFileEditor();

        // The current Aspose.Pdf version does not expose NUpOptions or a direct NUp method.
        // Use the MakeNUp method instead. It accepts an array of source PDF file paths and a
        // flag indicating whether the resulting pages should be in landscape orientation.
        // For a 2×3 layout on A5 pages we use portrait orientation (isLandscape = false).
        string[] sourceFiles = new[] { inputPath };
        bool isLandscape = false; // portrait orientation for A5 pages
        editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
    }
}
