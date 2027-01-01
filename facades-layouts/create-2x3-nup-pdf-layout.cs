// Create 2x3 N-up PDF Layout
//
// Demonstrates how to generate a PDF where each page contains a 2‑row by 3‑column N‑up layout using
// Aspose.Pdf's PdfFileEditor.MakeNUp method.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for the source PDF and the N-up result
        const string inputPath  = "input.pdf";
        const string outputPath = "nup_output.pdf";

        // Verify that the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so no using block is needed
            PdfFileEditor editor = new PdfFileEditor();

            // Create a 2‑by‑3 N‑up layout (2 rows, 3 columns)
            // The MakeNUp overload expects positional arguments, not named ones.
            editor.MakeNUp(inputPath, outputPath, 2, 3);

            Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during N‑up creation: {ex.Message}");
        }
    }
}
