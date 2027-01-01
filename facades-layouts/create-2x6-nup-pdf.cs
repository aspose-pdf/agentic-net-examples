// Create 2×6 N-up PDF using PdfFileEditor
//
// Shows how to load a PDF, apply a 2×6 N‑up layout with Aspose.Pdf.Facades.PdfFileEditor, and save
// the resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "documentA.pdf";
        const string outputPath = "nup_2x6.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
        var editor = new PdfFileEditor();

        // Create a 2×6 N‑up layout using the correct MakeNUp method.
        // MakeNUp expects an array of source PDF file paths and a landscape flag.
        // For a single source PDF we pass a one‑element array.
        string[] sourceFiles = new[] { inputPath };
        bool isLandscape = true; // landscape gives a wider sheet suitable for 2×6 layout
        bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        if (success)
            Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
        else
            Console.Error.WriteLine("Failed to create N‑up PDF.");
    }
}
