// Set Ledger Page Size and Zoom on Specific PDF Pages
//
// Shows how to resize selected pages to Ledger dimensions and apply a 1.15 zoom factor using
// Aspose.Pdf Document API and PdfPageEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // <-- added namespace for PdfPageEditor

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

        // Ledger size = 17" x 11" (landscape) => 1224 x 792 points (1 inch = 72 points)
        const double ledgerWidth = 17 * 72;   // 1224 points
        const double ledgerHeight = 11 * 72;  // 792 points

        // Pages to modify (1‑based indexing as used by Aspose.Pdf)
        int[] targetPages = { 88, 90, 92 };

        // ------------------------------------------------------------
        // 1. Change the page size using the high‑level Document API.
        // ------------------------------------------------------------
        var document = new Document(inputPath);
        foreach (int pageNumber in targetPages)
        {
            if (pageNumber > document.Pages.Count)
            {
                Console.Error.WriteLine($"Page {pageNumber} does not exist in the document.");
                continue;
            }

            var page = document.Pages[pageNumber];
            // Set explicit width/height for Ledger and mark it as landscape.
            page.SetPageSize(ledgerWidth, ledgerHeight);
            page.PageInfo.IsLandscape = true;
        }

        // Save the intermediate document (size changes only).
        document.Save(outputPath);

        // ------------------------------------------------------------
        // 2. Apply a zoom factor to the same pages using PdfPageEditor.
        // ------------------------------------------------------------
        using (var editor = new PdfPageEditor())
        {
            editor.BindPdf(outputPath);
            editor.ProcessPages = targetPages;   // affect only the selected pages (1‑based)
            editor.Zoom = 1.15f;                 // 115% zoom
            editor.Save(outputPath);
        }

        Console.WriteLine($"Pages {string.Join(", ", targetPages)} updated and saved to '{outputPath}'.");
    }
}
