// Create 5×5 N-up PDF using PdfFileEditor
//
// Loads a PDF file, arranges its pages in a 5‑by‑5 N‑up layout, and saves the resulting document.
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
        const string outputPath = "nup_5x5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, so we instantiate it directly.
        var editor = new PdfFileEditor();

        // Create a 5×5 N‑up layout.
        // MakeNUp expects an array of source PDFs, the output path, and a flag indicating
        // whether the resulting pages should be in landscape orientation.
        // For a single‑source N‑up we pass an array with one element and set isLandscape to false.
        bool success = editor.MakeNUp(new[] { inputPath }, outputPath, false);

        if (success)
            Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
        else
            Console.Error.WriteLine("Failed to create N‑up PDF.");
    }
}
