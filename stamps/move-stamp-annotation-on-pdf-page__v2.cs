// Move Stamp Annotation on PDF Page
//
// Shows how to load a PDF, locate a stamp annotation on a given page, change its position to new
// coordinates, and save the updated document.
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
        const int pageNumber = 4;          // 1‑based page index
        const int stampIndex = 0;          // zero‑based index of the stamp on the page
        const double newX = 250;           // new lower‑left X coordinate
        const double newY = 350;           // new lower‑left Y coordinate

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF using the core Document API.
        Document pdfDoc = new Document(inputPath);

        // Validate the requested page exists.
        if (pageNumber < 1 || pageNumber > pdfDoc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist in the document.");
            return;
        }

        Page page = pdfDoc.Pages[pageNumber];

        // Ensure the page contains at least the requested stamp index.
        if (stampIndex < 0 || stampIndex >= page.Annotations.Count)
        {
            Console.Error.WriteLine($"Stamp index {stampIndex} is out of range on page {pageNumber}.");
            return;
        }

        // The stamp is stored as a StampAnnotation (a subclass of Annotation).
        Annotation annotation = page.Annotations[stampIndex];
        if (annotation is not StampAnnotation stamp)
        {
            Console.Error.WriteLine($"Annotation at index {stampIndex} on page {pageNumber} is not a stamp.");
            return;
        }

        // Preserve the original width and height of the stamp.
        double width = stamp.Rect.URX - stamp.Rect.LLX;
        double height = stamp.Rect.URY - stamp.Rect.LLY;

        // Move the stamp to the new coordinates.
        stamp.Rect = new Rectangle(newX, newY, newX + width, newY + height);

        // Save the modified PDF.
        pdfDoc.Save(outputPath);
        Console.WriteLine($"Stamp moved on page {pageNumber} and saved to '{outputPath}'.");
    }
}
