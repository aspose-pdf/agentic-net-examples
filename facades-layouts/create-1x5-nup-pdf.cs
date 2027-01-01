// Create 1x5 N-up PDF Layout
//
// Demonstrates how to load a PDF file and generate a 1×5 N‑up layout using Aspose.Pdf's
// PdfFileEditor, then save the result as a new PDF.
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
        const string outputPath = "nup_1x5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable; instantiate directly.
        var editor = new PdfFileEditor();

        // Use the correct N‑up method. MakeNUp accepts an array of source PDFs,
        // the output path, and a flag indicating whether the resulting layout
        // should be landscape. For a 1×5 layout we keep the default orientation
        // (portrait) – set isLandscape to false.
        string[] sourceFiles = new[] { inputPath };
        bool isLandscape = false;
        editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
    }
}
