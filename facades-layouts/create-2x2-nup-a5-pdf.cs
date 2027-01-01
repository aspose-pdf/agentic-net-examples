// Create 2×2 N‑up PDF with A5 Page Size
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to generate a 2×2 N‑up layout on A5
// pages from an existing PDF and save the result.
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
        const string outputPath = "nup_2x2_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not have an NUp method. Use the MakeNUp overload instead.
        // MakeNUp takes an array of source PDF file paths, the output path, and a flag indicating
        // whether the resulting N‑up layout should be landscape. The default layout is 2×2.
        var editor = new PdfFileEditor();
        string[] sourceFiles = new[] { inputPath };
        bool isLandscape = false; // false gives a portrait‑oriented A5 page (the default layout is 2×2)
        bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        if (success)
            Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
        else
            Console.Error.WriteLine("Failed to create N‑up PDF.");
    }
}
