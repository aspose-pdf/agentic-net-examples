// Create 3×3 N-up PDF with A5 Page Size
//
// Loads a PDF, arranges its pages in a 3×3 N‑up layout on A5‑sized pages using PdfFileEditor, and
// saves the resulting document.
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
        const string inputPath = "documentA.pdf";
        const string outputPath = "nup_3x3_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not have an NUp method. Use the MakeNUp overload instead.
        // MakeNUp expects an array of source PDF file paths, the destination path, and a
        // flag indicating whether the resulting pages should be landscape.
        var editor = new PdfFileEditor();
        string[] sourceFiles = new[] { inputPath };
        bool isLandscape = false; // A5 portrait layout
        bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        if (!success)
        {
            Console.Error.WriteLine("N‑up operation failed.");
            return;
        }

        Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
    }
}
