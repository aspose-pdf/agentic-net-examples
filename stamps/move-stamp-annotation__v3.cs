// Move Stamp Annotation on a PDF Page
//
// Demonstrates loading a PDF, locating a specific stamp annotation by page and index, moving it to
// new coordinates while preserving its size, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        // Paths to the source PDF and the output PDF
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify that the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Page number (1‑based), stamp index (0‑based) and new coordinates
        int pageNumber = 9;      // page 9 (Document.Pages is 1‑based)
        int stampIndex = 2;      // third stamp on the page (index starts at 0)
        double newX = 500;       // X coordinate (lower‑left corner)
        double newY = 600;       // Y coordinate (lower‑left corner)

        // Load the PDF using the core Document API
        Document pdfDoc = new Document(inputPath);

        // Ensure the requested page exists
        if (pageNumber < 1 || pageNumber > pdfDoc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist in the document (pages: {pdfDoc.Pages.Count}).");
            return;
        }

        Page page = pdfDoc.Pages[pageNumber];

        // Find the stamp annotation at the requested index (0‑based)
        StampAnnotation targetStamp = null;
        int currentIndex = 0;
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation stamp)
            {
                if (currentIndex == stampIndex)
                {
                    targetStamp = stamp;
                    break;
                }
                currentIndex++;
            }
        }

        if (targetStamp == null)
        {
            Console.Error.WriteLine($"Stamp with index {stampIndex} not found on page {pageNumber}.");
            return;
        }

        // Preserve the original stamp size while moving it to the new coordinates
        Rectangle oldRect = targetStamp.Rect;
        double width = oldRect.URX - oldRect.LLX;
        double height = oldRect.URY - oldRect.LLY;
        targetStamp.Rect = new Rectangle(newX, newY, newX + width, newY + height);

        // Save the modified PDF
        pdfDoc.Save(outputPath);
        Console.WriteLine($"Stamp moved and PDF saved to '{outputPath}'.");
    }
}
