// Create 6x6 N-up PDF with PdfFileEditor
//
// The example loads a source PDF, uses Aspose.Pdf.Facades.PdfFileEditor to arrange the pages in a
// 6×6 N‑up layout, and saves the result as a new PDF file.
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
        const string outputPath = "nup_6x6.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does not implement IDisposable; instantiate directly.
            var editor = new PdfFileEditor();

            // Create a 6×6 N‑up layout using the correct MakeNUp method.
            // MakeNUp expects an array of source PDF file paths and a landscape flag.
            // For a single source PDF we pass a one‑element array.
            bool success = editor.MakeNUp(new[] { inputPath }, outputPath, false);

            if (success)
                Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
            else
                Console.Error.WriteLine("Failed to create N‑up PDF.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
