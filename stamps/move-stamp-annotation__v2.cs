// Move Stamp Annotation on a PDF Page
//
// Demonstrates loading a PDF, locating a stamp annotation on a specific page, moving it to new
// coordinates while preserving its size, and saving the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const int pageNumber = 8;          // 1‑based page index
        const int stampIndex = 1;          // 0‑based stamp index on the page
        const double newX = 450;           // new lower‑left X coordinate
        const double newY = 550;           // new lower‑left Y coordinate

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Load the PDF using the core Document API
        Document doc = new Document(inputPath);

        // Validate page number
        if (pageNumber < 1 || pageNumber > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist. Document has {doc.Pages.Count} pages.");
            return;
        }

        Page page = doc.Pages[pageNumber];

        // Validate stamp index
        if (stampIndex < 0 || stampIndex >= page.Annotations.Count)
        {
            Console.Error.WriteLine($"Stamp index {stampIndex} is out of range. Page {pageNumber} has {page.Annotations.Count} annotations.");
            return;
        }

        // Retrieve the stamp annotation (StampAnnotation is the core type for PDF stamps)
        StampAnnotation stamp = page.Annotations[stampIndex] as StampAnnotation;
        if (stamp == null)
        {
            Console.Error.WriteLine($"Annotation at index {stampIndex} on page {pageNumber} is not a stamp.");
            return;
        }

        // Preserve the original stamp size while moving it
        double width = stamp.Rect.URX - stamp.Rect.LLX;
        double height = stamp.Rect.URY - stamp.Rect.LLY;
        stamp.Rect = new Rectangle(newX, newY, newX + width, newY + height);

        // Save the modified PDF
        doc.Save(outputPath);
        Console.WriteLine($"Stamp moved and saved to '{outputPath}'.");
    }
}
