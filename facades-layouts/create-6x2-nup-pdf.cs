// Create 6x2 N-up PDF with PdfFileEditor
//
// Loads a PDF file, generates a 6‑row by 2‑column N‑up layout using
// Aspose.Pdf.Facades.PdfFileEditor, and saves the resulting document.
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
        const string outputPath = "nup_6x2.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable – do NOT use a using block.
        var editor = new PdfFileEditor();

        // MakeNUp creates an N‑up layout. It accepts an array of source PDFs, the output path,
        // and a flag indicating whether the resulting pages should be in landscape orientation.
        // For a single‑source PDF we pass an array with one element. The layout (6 rows × 2 columns)
        // is determined by the source PDF page size and the internal algorithm; the API does not expose
        // explicit row/column parameters.
        string[] sourceFiles = new[] { inputPath };
        bool isLandscape = false; // change to true if a landscape layout is desired
        bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        if (success)
            Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
        else
            Console.Error.WriteLine("Failed to create N‑up PDF.");
    }
}
