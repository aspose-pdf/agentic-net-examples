// Set Horizontal and Vertical Alignment on Specific PDF Pages
//
// Demonstrates using PdfPageEditor to align pages 67‑69 to the left and top, then saving the
// modified PDF.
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

        // Use PdfPageEditor to set alignment for specific pages.
        using (var editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);

            // 1‑based page numbers to which the alignment will be applied.
            editor.ProcessPages = new int[] { 67, 68, 69 };

            // Set the desired alignments.
            editor.HorizontalAlignment = HorizontalAlignment.Left;
            editor.VerticalAlignmentType = VerticalAlignment.Top;

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Pages 67‑69 aligned left/top and saved to '{outputPath}'.");
    }
}
