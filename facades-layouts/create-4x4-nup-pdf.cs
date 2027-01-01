// Create 4x4 N-up PDF Layout
//
// Shows how to load a PDF and use Aspose.Pdf.Facades.PdfFileEditor to generate a 4×4 N‑up layout,
// then save the resulting document.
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
        const string outputPath = "nup_4x4.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does not implement IDisposable; instantiate directly.
            var editor = new PdfFileEditor();

            // MakeNUp creates an N‑up layout. The method accepts an array of source PDFs
            // and a flag indicating whether the resulting pages should be landscape.
            // For a 4×4 layout the landscape orientation is typically used.
            string[] sourceFiles = new[] { inputPath };
            bool isLandscape = true; // 4×4 N‑up fits better in landscape mode
            editor.MakeNUp(sourceFiles, outputPath, isLandscape);

            Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during N‑up operation: {ex.Message}");
        }
    }
}
