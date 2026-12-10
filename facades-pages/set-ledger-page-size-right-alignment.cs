// Set Ledger Page Size and Right Alignment for Specific PDF Pages
//
// Demonstrates how to change the page size to Ledger and align the content to the right for pages
// 37‑39 of a PDF using Aspose.Pdf's PdfPageEditor.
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

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor does NOT implement IDisposable, so no using block is needed
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(inputPath);

        // Specify the pages to edit (1‑based indexing)
        editor.ProcessPages = new int[] { 37, 38, 39 };

        // Set page size to Ledger (8.5" x 14" = 612 x 1008 points)
        editor.PageSize = new PageSize(612, 1008);

        // Align page content to the right
        editor.HorizontalAlignment = HorizontalAlignment.Right;

        // Save the modified PDF
        editor.Save(outputPath);

        Console.WriteLine($"Pages 37‑39 updated (Ledger size, right‑aligned) and saved to '{outputPath}'.");
    }
}
