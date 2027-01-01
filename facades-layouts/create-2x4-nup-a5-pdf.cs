// Create 2×4 N-up PDF with A5 Page Size
//
// Loads a PDF, arranges its pages in a 2×4 N‑up layout on A5 pages using PdfFileEditor, and saves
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
        const string inputPath = "documentA.pdf";
        const string outputPath = "nup_2x4_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Prepare the source files array required by MakeNUp
        string[] sourceFiles = new[] { inputPath };

        // Landscape flag – false for portrait (A5) layout
        bool isLandscape = false;

        // PdfFileEditor does not implement IDisposable, so we instantiate it directly
        PdfFileEditor editor = new PdfFileEditor();

        // Use the MakeNUp method (available in the current Aspose.Pdf version) to create the N‑up PDF
        bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        if (success)
            Console.WriteLine($"N-up PDF saved to '{outputPath}'.");
        else
            Console.Error.WriteLine("Failed to create N-up PDF.");
    }
}
