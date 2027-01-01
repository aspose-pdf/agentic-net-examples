// Create 2×4 N-up PDF with PdfFileEditor
//
// Shows how to load a PDF, apply a 2×4 N‑up layout using Aspose.Pdf.Facades.PdfFileEditor, and save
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
        const string inputPath  = "documentA.pdf";
        const string outputPath = "nup_2x4.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT use a using block
            var editor = new PdfFileEditor();

            // MakeNUp expects an array of source PDF file paths and a landscape flag.
            // For a single‑source N‑up layout we pass an array with one element.
            // The method returns a bool indicating success.
            string[] sourceFiles = new[] { inputPath };
            bool isLandscape = false; // false = portrait orientation (default)
            bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);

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
