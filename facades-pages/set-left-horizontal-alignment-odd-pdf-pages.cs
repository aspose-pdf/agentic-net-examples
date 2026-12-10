// Set Left Horizontal Alignment on Odd PDF Pages
//
// Shows how to use Aspose.Pdf's PdfPageEditor to apply left horizontal alignment to odd-numbered
// pages (1‑19) of a PDF and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Get total number of pages (1‑based indexing)
        int totalPages;
        using (var doc = new Document(inputPath))
        {
            totalPages = doc.Pages.Count;
        }

        // Build an array of odd page numbers from 1 through 19 (or up to the last page)
        int maxPage = Math.Min(19, totalPages);
        int[] oddPages = Enumerable.Range(1, maxPage)
                                   .Where(p => p % 2 == 1)
                                   .ToArray();

        if (oddPages.Length == 0)
        {
            Console.WriteLine("No pages match the criteria – nothing to modify.");
            return;
        }

        // Configure PdfPageEditor
        var editor = new PdfPageEditor();
        editor.BindPdf(inputPath);
        // Specify which pages to process (1‑based page numbers)
        editor.ProcessPages = oddPages;
        // Apply left horizontal alignment to the selected pages
        editor.HorizontalAlignment = HorizontalAlignment.Left;
        // Save the modified PDF
        editor.Save(outputPath);

        Console.WriteLine($"PDF saved with left alignment on odd pages to '{outputPath}'.");
    }
}
