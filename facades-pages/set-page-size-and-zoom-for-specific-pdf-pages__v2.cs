// Set Page Size and Zoom for Specific PDF Pages
//
// Demonstrates how to change the page size of selected pages to Letter and apply a zoom factor by
// scaling the page dimensions using Aspose.Pdf.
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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document pdf = new Document(inputPath);

        // ---------------------------------------------------------------------
        // 1. Set the page size of pages 12‑14 to Letter (8.5" x 11").
        //    Aspose.Pdf does not expose a PageSize enum in older versions, so we
        //    use the explicit size in points (1 inch = 72 points).
        // ---------------------------------------------------------------------
        const double letterWidth = 8.5 * 72;   // 612 points
        const double letterHeight = 11 * 72;  // 792 points
        for (int pageNumber = 12; pageNumber <= 14 && pageNumber <= pdf.Pages.Count; pageNumber++)
        {
            var page = pdf.Pages[pageNumber];
            page.PageInfo.Width = letterWidth;
            page.PageInfo.Height = letterHeight;
        }

        // ---------------------------------------------------------------------
        // 2. Apply a zoom factor of 0.85 to page 13.
        //    PDF does not have a native "zoom" property; the visual effect can be
        //    achieved by scaling the page dimensions.
        // ---------------------------------------------------------------------
        const double zoomFactor = 0.85;
        if (pdf.Pages.Count >= 13)
        {
            var page = pdf.Pages[13];
            page.PageInfo.Width *= zoomFactor;
            page.PageInfo.Height *= zoomFactor;
        }

        // Save the modified PDF.
        pdf.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
