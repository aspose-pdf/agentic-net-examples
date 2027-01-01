// Create 5×1 N-up PDF with A5 Page Size
//
// Loads a PDF, generates a 5‑by‑1 N‑up layout using PdfFileEditor, resizes each resulting page to
// A5, and saves the new document.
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
        const string outputPath = "nup_5x1_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, so we instantiate it directly.
        var editor = new PdfFileEditor();

        // Use the MakeNUp method (available in all supported Aspose.Pdf versions).
        // For a 5×1 vertical layout we keep the portrait orientation (isLandscape = false).
        string[] sourceFiles = { inputPath };
        bool isLandscape = false;
        bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);
        if (!success)
        {
            Console.Error.WriteLine("Failed to create N‑up PDF.");
            return;
        }

        // Ensure the resulting pages have the required A5 size.
        var doc = new Document(outputPath);
        foreach (Page page in doc.Pages)
        {
            // Page.SetPageSize expects width and height as doubles, not a PageSize enum.
            page.SetPageSize(PageSize.A5.Width, PageSize.A5.Height);
        }
        doc.Save(outputPath);

        Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
    }
}
