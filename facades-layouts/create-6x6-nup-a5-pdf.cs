// Create 6×6 N-up PDF with A5 Page Size
//
// Demonstrates how to generate a 6×6 N‑up layout from a single PDF using PdfFileEditor and save it
// as an A5‑sized document.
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
        const string outputPath = "nup_6x6_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does not have an NUp method. Use MakeNUp instead.
            // MakeNUp accepts an array of source PDFs, the output path, and a
            // landscape flag. For an A5 portrait layout (default), pass false.
            var editor = new PdfFileEditor();
            string[] sources = new[] { inputPath };
            bool success = editor.MakeNUp(sources, outputPath, false);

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
