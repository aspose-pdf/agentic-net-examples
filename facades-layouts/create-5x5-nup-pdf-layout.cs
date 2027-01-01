// Create 5x5 N-up PDF Layout
//
// Demonstrates how to generate a PDF where each page contains a 5‑by‑5 grid of the original pages
// using Aspose.Pdf's PdfFileEditor.MakeNUp method.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "large_input.pdf";
        const string outputPath = "nup_5x5_output.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT wrap in using
            var editor = new PdfFileEditor();

            // Create a 5‑by‑5 N‑up layout (5 rows, 5 columns)
            // The MakeNUp overload expects positional arguments (source, destination, rows, columns)
            editor.MakeNUp(inputPath, outputPath, 5, 5);

            Console.WriteLine($"N‑up PDF created successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during N‑up creation: {ex.Message}");
        }
    }
}
