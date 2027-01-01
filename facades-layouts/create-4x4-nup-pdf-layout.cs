// Create 4x4 N-up PDF Layout
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to generate a PDF with a 4‑by‑4 N‑up
// layout, placing 16 original pages on each output page.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "nup_4x4.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does not implement IDisposable, so no using block.
            PdfFileEditor editor = new PdfFileEditor();

            // Create a 4‑by‑4 N‑up layout (4 rows, 4 columns).
            editor.MakeNUp(inputPath, outputPath, 4, 4);

            Console.WriteLine($"N‑up PDF created: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during N‑up creation: {ex.Message}");
        }
    }
}