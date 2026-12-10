// Extract First Five Pages from PDF
//
// Demonstrates how to extract pages 1‑5 from an existing PDF using Aspose.Pdf's
// PdfFileEditor.SplitToBulks method and save the result to a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "Extracted";
        // Build the full path for the result file at runtime.
        string resultPdf = Path.Combine(outputFolder, "FirstFivePages.pdf");

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputFolder);

        // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block.
        var editor = new PdfFileEditor();

        // Use SplitToBulks to extract pages 1‑5. The method expects the input file path and an
        // array of page‑range arrays (each range is [start, end] inclusive).
        // It returns an array of MemoryStream objects, each containing a split part.
        MemoryStream[] parts = editor.SplitToBulks(
            inputPdf,
            new int[][] { new int[] { 1, 5 } } // page range 1‑5
        );

        if (parts.Length == 0)
        {
            Console.Error.WriteLine("Split operation did not produce any output.");
            return;
        }

        // The first (and only) part contains the desired pages.
        using (var output = new FileStream(resultPdf, FileMode.Create, FileAccess.Write))
        {
            parts[0].CopyTo(output);
        }

        Console.WriteLine($"First five pages saved to '{resultPdf}'.");
    }
}
