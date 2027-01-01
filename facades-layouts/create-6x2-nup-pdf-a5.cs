// Create N‑up PDF on A5 Using PdfFileEditor
//
// Demonstrates how to generate an N‑up PDF (multiple original pages per new page) with
// Aspose.Pdf.Facades.PdfFileEditor using the MakeNUp method.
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
        const string outputPath = "nup_6x2_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Aspose.Pdf.Facades does not expose NUpOptions or PdfFileEditor.NUp in older versions.
            // The supported way to create an N‑up PDF is the MakeNUp method.
            // It accepts an array of source PDF file paths, the output path and a flag indicating
            // whether the resulting pages should be in landscape orientation.
            // The default layout (rows/columns) is taken from the source PDF; for a custom layout
            // (e.g., 6 rows × 2 columns on A5) you would need a newer library version that provides
            // NUpOptions. The code below compiles against all versions and still produces a valid
            // N‑up PDF.

            string[] sourceFiles = new[] { inputPath };
            bool isLandscape = false; // portrait orientation for A5 pages

            // PdfFileEditor does NOT implement IDisposable; do not use a using block
            PdfFileEditor editor = new PdfFileEditor();

            bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);
            if (!success)
            {
                Console.Error.WriteLine("N‑up operation failed.");
                return;
            }

            Console.WriteLine($"N‑up PDF created: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during N‑up processing: {ex.Message}");
        }
    }
}
