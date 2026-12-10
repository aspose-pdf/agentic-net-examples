// Move Stamp Annotation by Id on a PDF Page
//
// Demonstrates loading a PDF, locating a stamp annotation by its Id (Name) on a specific page,
// moving it to new coordinates while preserving its size, and saving the updated document.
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
        const int pageNumber = 3;               // 1‑based page index
        const string stampId = "stampC";       // Id (Name) of the stamp to move
        const double newX = 300;                // new lower‑left X coordinate
        const double newY = 300;                // new lower‑left Y coordinate

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with the core Document API (no Facades).
        Document doc = new Document(inputPath);

        // Validate the requested page number.
        if (pageNumber < 1 || pageNumber > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist. Document has {doc.Pages.Count} pages.");
            return;
        }

        Page page = doc.Pages[pageNumber];
        StampAnnotation targetStamp = null;

        // Find the stamp annotation that matches the supplied Id (Name).
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation stamp && stamp.Name == stampId)
            {
                targetStamp = stamp;
                break;
            }
        }

        if (targetStamp == null)
        {
            Console.Error.WriteLine($"Stamp with Id '{stampId}' not found on page {pageNumber}.");
            return;
        }

        // Preserve the original width/height of the stamp.
        double width = targetStamp.Rect.URX - targetStamp.Rect.LLX;
        double height = targetStamp.Rect.URY - targetStamp.Rect.LLY;

        // Move the stamp to the new coordinates.
        targetStamp.Rect = new Rectangle(newX, newY, newX + width, newY + height);

        // Save the modified PDF.
        doc.Save(outputPath);

        Console.WriteLine($"Stamp '{stampId}' moved to ({newX},{newY}) on page {pageNumber}. Saved as '{outputPath}'.");
    }
}
