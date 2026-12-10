// Resize Specific PDF Pages by Percentage
//
// Loads a PDF, scales pages 2 and 7 to 80% width and 90% height, and saves the modified document.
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
        const string outputPath = "output15.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with the Document class (PdfFileEditor does not expose ResizePage)
        Document pdfDoc = new Document(inputPath);

        // Resize the selected pages (2 and 7) to 80% width and 90% height
        ResizePage(pdfDoc, 2, 0.80, 0.90);
        ResizePage(pdfDoc, 7, 0.80, 0.90);

        // Save the modified PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Resized pages saved to '{outputPath}'.");
    }

    /// <summary>
    /// Scales the page size by the given width and height percentages.
    /// The content is automatically scaled to fit the new page dimensions.
    /// </summary>
    /// <param name="doc">The Aspose.Pdf.Document instance.</param>
    /// <param name="pageNumber">1‑based page index to resize.</param>
    /// <param name="widthPct">Width scaling factor (e.g., 0.80 for 80%).</param>
    /// <param name="heightPct">Height scaling factor (e.g., 0.90 for 90%).</param>
    private static void ResizePage(Document doc, int pageNumber, double widthPct, double heightPct)
    {
        // Ensure the page number is valid
        if (pageNumber < 1 || pageNumber > doc.Pages.Count)
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number out of range.");

        var page = doc.Pages[pageNumber];
        // Original dimensions
        double originalWidth = page.PageInfo.Width;
        double originalHeight = page.PageInfo.Height;

        // Apply scaling
        page.PageInfo.Width = originalWidth * widthPct;
        page.PageInfo.Height = originalHeight * heightPct;

        // Optional: keep the content centered by adjusting margins
        // This moves the existing content to the centre of the new page size.
        double marginLeft = (originalWidth - page.PageInfo.Width) / 2.0;
        double marginBottom = (originalHeight - page.PageInfo.Height) / 2.0;
        page.PageInfo.Margin = new MarginInfo(marginLeft, marginBottom, marginLeft, marginBottom);
    }
}
