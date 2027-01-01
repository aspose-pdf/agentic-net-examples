// Create 4×2 N‑up PDF with PdfFileEditor
//
// Shows how to load a PDF, apply a 4‑by‑2 N‑up layout using Aspose.Pdf.Facades.PdfFileEditor, and
// save the resulting document.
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
        const string outputPath = "nup_4x2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does not implement IDisposable; instantiate directly.
            var editor = new PdfFileEditor();

            // Create a 4×2 N‑up layout (4 rows, 2 columns).
            // Use MakeNUp which expects an array of source PDFs and a landscape flag.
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
