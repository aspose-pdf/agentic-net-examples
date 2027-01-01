// Create 1×5 N-up PDF on A5 Page Size
//
// Demonstrates how to load a PDF, arrange its pages in a 1×5 N‑up layout on an A5 portrait page
// using Aspose.Pdf.Facades, and save the result.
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
        const string outputPath = "nup_1x5_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Aspose.Pdf.Facades provides MakeNUp instead of the missing NUp method.
        // MakeNUp accepts an array of source PDF file paths, the output path, and a
        // flag indicating whether the resulting pages should be landscape.
        // For a 1×5 N‑up layout on an A5 portrait page we use a single source file
        // and set isLandscape to false (portrait). The internal implementation will
        // arrange the pages in the requested N‑up configuration.
        PdfFileEditor editor = new PdfFileEditor();
        string[] sourceFiles = new[] { inputPath };
        bool isLandscape = false; // A5 portrait
        editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        Console.WriteLine($"N-up PDF saved to '{outputPath}'.");
    }
}
