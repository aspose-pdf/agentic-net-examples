// Resize Specific PDF Pages to Absolute Size
//
// Shows how to load a PDF with Aspose.Pdf, change the dimensions of selected pages (1 and 6) to a
// fixed 400 × 600 point size, and save the modified document.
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
        const string outputPath = "output14.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF with the Document class (PdfFileEditor does not provide page‑resize APIs)
        Document pdfDoc = new Document(inputPath);

        // Helper to resize a page to the absolute size 400x600 points
        void ResizePage(int pageNumber)
        {
            if (pageNumber < 1 || pageNumber > pdfDoc.Pages.Count)
                return; // page out of range – silently ignore

            Page page = pdfDoc.Pages[pageNumber];
            // Two equivalent ways – either set the PageInfo dimensions directly
            page.PageInfo.Width = 400;
            page.PageInfo.Height = 600;
            // or use the convenience method SetPageSize (uncomment if preferred)
            // page.SetPageSize(400, 600);
        }

        // Resize the required pages (1‑based indexing)
        ResizePage(1);
        ResizePage(6);

        // Save the modified PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Resized pages saved to '{outputPath}'.");
    }
}
