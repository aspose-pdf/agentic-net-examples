// Create 2x2 N-up PDF Layout
//
// Demonstrates using Aspose.Pdf.Facades.PdfFileEditor.MakeNUp to generate a PDF with a 2‑by‑2 N‑up
// layout (2 rows, 2 columns).
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "nup_output.pdf";

        // Verify that the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so do NOT wrap it in a using block
            var editor = new PdfFileEditor();

            // Create a 2‑by‑2 N‑up layout (2 rows, 2 columns)
            // The MakeNUp overload expects positional arguments (input, output, rows, columns)
            editor.MakeNUp(inputPath, outputPath, 2, 2);

            Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
