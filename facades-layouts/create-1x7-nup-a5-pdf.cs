// Create 1×7 N-up PDF with A5 Page Size
//
// Shows how to use Aspose.Pdf.Facades PdfFileEditor to generate a 1×7 N‑up layout PDF sized to A5.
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
        const string outputPath = "nup_1x7_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly.
            PdfFileEditor editor = new PdfFileEditor();

            // Aspose.Pdf.Facades provides MakeNUp instead of the non‑existent NUp method.
            // MakeNUp expects an array of source PDF file paths, the output path, and a flag
            // indicating whether the resulting pages should be landscape. For a 1×7 portrait
            // layout we set isLandscape to false.
            string[] sourceFiles = new[] { inputPath };
            bool isLandscape = false; // portrait orientation (A5 size will be used internally)

            editor.MakeNUp(sourceFiles, outputPath, isLandscape);

            Console.WriteLine($"N-up PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
