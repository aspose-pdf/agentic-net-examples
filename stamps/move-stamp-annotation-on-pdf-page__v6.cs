// Move Stamp Annotation on a PDF Page
//
// Demonstrates loading a PDF, locating a stamp annotation by its Name on a specific page, moving it
// to new coordinates while preserving its size, and saving the updated document.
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
        const int pageNumber = 7; // 1‑based page index used by Aspose.Pdf
        const string stampName = "stampG"; // StampAnnotation uses the Name property for identification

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
            Console.Error.WriteLine($"Page {pageNumber} is out of range. Document has {doc.Pages.Count} pages.");
            return;
        }

        Page page = doc.Pages[pageNumber];

        // Locate the stamp annotation that has the required Name.
        StampAnnotation? stamp = null;
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation s && s.Name == stampName)
            {
                stamp = s;
                break;
            }
        }

        if (stamp == null)
        {
            Console.Error.WriteLine($"Stamp with Name '{stampName}' not found on page {pageNumber}.");
            return;
        }

        // Preserve the original stamp size.
        double width = stamp.Rect.URX - stamp.Rect.LLX;
        double height = stamp.Rect.URY - stamp.Rect.LLY;

        // New lower‑left corner coordinates.
        double newX = 700;
        double newY = 700;

        // Apply the new position while keeping the size unchanged.
        stamp.Rect = new Rectangle(newX, newY, newX + width, newY + height);

        // Save the updated PDF.
        doc.Save(outputPath);

        Console.WriteLine($"Stamp '{stampName}' moved to ({newX},{newY}) on page {pageNumber} and saved to '{outputPath}'.");
    }
}
