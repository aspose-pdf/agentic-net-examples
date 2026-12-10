// Set Vertical Alignment Top on Specific PDF Page
//
// Shows how to use PdfPageEditor to set the vertical alignment of page 13 to Top and save the
// updated PDF.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor is used to modify page‑level properties.
        // Use the ProcessPages property to target specific pages and the
        // VerticalAlignmentType property to set the alignment.
        using (var editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);
            editor.ProcessPages = new int[] { 13 };               // 1‑based page number
            editor.VerticalAlignmentType = VerticalAlignment.Top; // set alignment
            editor.Save(outputPath);
        }

        Console.WriteLine($"Vertical alignment set to Top on page 13. Saved to '{outputPath}'.");
    }
}
