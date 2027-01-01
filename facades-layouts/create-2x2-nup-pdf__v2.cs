// Create 2×2 N-up PDF with PdfFileEditor
//
// Shows how to load a PDF file and generate a 2×2 N‑up layout using
// Aspose.Pdf.Facades.PdfFileEditor, then save the resulting document.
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
        const string outputPath = "nup_2x2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable; instantiate directly.
        var editor = new PdfFileEditor();

        // MakeNUp expects an array of source PDF file paths and a landscape flag.
        string[] sourceFiles = new[] { inputPath };
        bool isLandscape = false; // set to true if you want the N‑up layout in landscape orientation

        bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);
        if (!success)
        {
            Console.Error.WriteLine("N‑up operation failed.");
            return;
        }

        Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
    }
}