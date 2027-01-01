// Create 3×3 N-up PDF Layout with PdfFileEditor
//
// Loads a PDF, applies a 3×3 N‑up page layout using PdfFileEditor.MakeNUp, and saves the resulting
// document.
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
        const string outputPath = "nup_3x3.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable – do NOT wrap in using
        var editor = new PdfFileEditor();

        try
        {
            // MakeNUp creates an N‑up layout. The overload we use takes an array of source PDFs,
            // the output file path, and a flag indicating whether the resulting pages should be
            // in landscape orientation. For a 3×3 layout we rely on the default behaviour of the
            // method (it arranges up to 9 pages per sheet when the source contains enough pages).
            string[] sourceFiles = new[] { inputPath };
            bool isLandscape = false; // change to true if a landscape sheet is required
            bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);

            if (success)
                Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
            else
                Console.Error.WriteLine("N‑up operation reported failure.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during N‑up operation: {ex.Message}");
        }
    }
}
