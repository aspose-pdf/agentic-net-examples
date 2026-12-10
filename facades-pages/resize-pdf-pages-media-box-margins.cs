// Resize PDF Pages Using MediaBox Margins
//
// Loads a PDF, reduces each page size by applying a 12 % margin on all sides by modifying the
// MediaBox via PageInfo, and saves the resized document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Document, Page, PageInfo

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output8.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document (PdfFileEditor does not expose ResizeOptions in older versions)
        Document pdfDoc = new Document(inputPath);

        // Percentage margin to apply on each side (12 %)
        const double marginPercent = 12.0;

        // Resize every page by adjusting its MediaBox (PageInfo.Width/Height)
        foreach (Page page in pdfDoc.Pages)
        {
            // Original dimensions
            double originalWidth  = page.PageInfo.Width;
            double originalHeight = page.PageInfo.Height;

            // Compute margin values (percentage of the original dimension)
            double marginX = originalWidth  * marginPercent / 100.0;
            double marginY = originalHeight * marginPercent / 100.0;

            // Apply the new size – this effectively changes the MediaBox
            page.PageInfo.Width  = originalWidth  - 2 * marginX;
            page.PageInfo.Height = originalHeight - 2 * marginY;
        }

        // Save the resized PDF
        pdfDoc.Save(outputPath);
        Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
    }
}
