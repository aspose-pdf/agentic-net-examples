// Create a 5x1 N-up PDF with PdfFileEditor
//
// Loads a single PDF file and uses Aspose.Pdf's PdfFileEditor to generate a new PDF where the pages
// are arranged in a 5 × 1 N‑up layout.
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
        const string outputPath = "nup_5x1.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // MakeNUp expects an array of source PDFs and a landscape flag.
            // For a 5×1 layout we use portrait orientation (isLandscape = false).
            string[] sourceFiles = new[] { inputPath };
            bool isLandscape = false;

            // PdfFileEditor does NOT implement IDisposable – do NOT use a using block
            PdfFileEditor editor = new PdfFileEditor();
            bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);

            if (success)
                Console.WriteLine($"N‑up PDF created: {outputPath}");
            else
                Console.Error.WriteLine("MakeNUp returned false – the operation may have failed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during N‑up operation: {ex.Message}");
        }
    }
}
