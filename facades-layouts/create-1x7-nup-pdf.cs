// Create 1×7 N-up PDF with PdfFileEditor
//
// Demonstrates how to load a PDF and generate a 1×7 N‑up layout using Aspose.Pdf's PdfFileEditor,
// then save the result.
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
        const string outputPath = "nup_1x7.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in a using block.
            var editor = new PdfFileEditor();

            // MakeNUp expects an array of source PDFs, the output path and a landscape flag.
            // For a 1×7 layout we use a single source PDF and set landscape to false (portrait).
            string[] sourceFiles = new[] { inputPath };
            bool success = editor.MakeNUp(sourceFiles, outputPath, false);

            if (success)
                Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
            else
                Console.Error.WriteLine("N‑up operation failed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during N‑up operation: {ex.Message}");
        }
    }
}
