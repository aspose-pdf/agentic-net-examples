// Create 3x3 N-up PDF Layout
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to combine nine pages into a single page
// arranged in three rows and three columns with the MakeNUp method.
//
// Aspose.PDF for .NET 26.11.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "nup_3x3.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does not implement IDisposable, so we instantiate it directly.
            PdfFileEditor editor = new PdfFileEditor();

            // Create a 3‑by‑3 N‑up layout (3 rows, 3 columns).
            editor.MakeNUp(inputPath, outputPath, 3, 3);

            Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}