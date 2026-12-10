// Horizontally Center Specific PDF Pages
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfPageEditor to horizontally center selected pages
// (30, 32, 34) in a PDF and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "aligned_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor implements IDisposable, so wrap it in a using block.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the source PDF.
            editor.BindPdf(inputPath);

            // Specify the pages to be centered (1‑based indexing).
            editor.ProcessPages = new int[] { 30, 32, 34 };

            // Apply horizontal centering.
            editor.HorizontalAlignment = HorizontalAlignment.Center;

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Pages 30, 32, 34 have been horizontally centered and saved to '{outputPath}'.");
    }
}
