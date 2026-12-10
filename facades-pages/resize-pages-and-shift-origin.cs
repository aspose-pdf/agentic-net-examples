// Resize Specific Pages to Letter and Shift Page Origin
//
// Demonstrates how to change the size of pages 9‑11 to Letter dimensions and move the content
// origin of page 10 by adjusting margins using Aspose.Pdf.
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

        // Load the PDF document.
        Document doc = new Document(inputPath);

        // -----------------------------------------------------------------
        // 1. Change page size to Letter (612 x 792 points) for pages 9, 10 and 11.
        // -----------------------------------------------------------------
        const double letterWidth = 612;   // 8.5 inches * 72 points per inch
        const double letterHeight = 792;  // 11 inches * 72 points per inch
        int[] pagesToResize = { 9, 10, 11 };
        foreach (int pageNumber in pagesToResize)
        {
            // Ensure the page exists (Aspose uses 1‑based indexing).
            if (pageNumber <= doc.Pages.Count)
            {
                Page page = doc.Pages[pageNumber];
                page.PageInfo.Width = letterWidth;
                page.PageInfo.Height = letterHeight;
            }
        }

        // -----------------------------------------------------------------
        // 2. Move the origin of page 10 to (30, 5).
        //    In Aspose.Pdf the origin can be shifted by adjusting the page margins.
        // -----------------------------------------------------------------
        const int originPage = 10;
        if (originPage <= doc.Pages.Count)
        {
            Page page = doc.Pages[originPage];
            // Set left and bottom margins to shift the content origin.
            page.PageInfo.Margin = new MarginInfo { Left = 30, Bottom = 5 };
        }

        // Save the modified PDF.
        doc.Save(outputPath);
        Console.WriteLine($"PDF processed and saved to '{outputPath}'.");
    }
}
