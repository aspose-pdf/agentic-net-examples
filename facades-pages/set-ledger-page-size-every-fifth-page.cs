// Set Ledger Page Size on Every Fifth PDF Page
//
// Loads a PDF, limits processing to the first 25 pages, and changes the page size to Ledger (17" x
// 11") on every fifth page before saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document pdf = new Document(inputPath);

        // Determine the number of pages to process (up to 25 or the total page count).
        int totalPages = pdf.Pages.Count;
        int maxPage = Math.Min(25, totalPages);

        // Ledger size in points (1 point = 1/72 inch). 17" x 11" = 1224 x 792.
        const double ledgerWidth = 1224;   // 17 inches * 72
        const double ledgerHeight = 792;   // 11 inches * 72

        // Set Ledger page size on every 5th page up to the determined limit.
        for (int pageNumber = 5; pageNumber <= maxPage; pageNumber += 5)
        {
            var page = pdf.Pages[pageNumber];
            page.PageInfo.Width = ledgerWidth;
            page.PageInfo.Height = ledgerHeight;
            page.PageInfo.IsLandscape = true; // optional, makes orientation explicit
        }

        // Save the modified PDF.
        pdf.Save(outputPath);
        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
