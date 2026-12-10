// Move Stamp Annotation by ID on a PDF Page
//
// Demonstrates loading a PDF, locating a stamp annotation by its Name property on a specific page,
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const int    pageNumber = 4;          // 1‑based page index
        const string stampId    = "stampD";   // Name of the stamp to move
        const double xCoord     = 400;        // new lower‑left X coordinate
        const double yCoord     = 400;        // new lower‑left Y coordinate

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with the core Document class (no Facades).
        Document pdfDoc = new Document(inputPath);

        // Get the requested page (pages collection is 1‑based).
        Page page = pdfDoc.Pages[pageNumber];

        // Locate the stamp annotation that has the specified Name.
        StampAnnotation stamp = null;
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation s && s.Name == stampId)
            {
                stamp = s;
                break;
            }
        }

        if (stamp == null)
        {
            Console.Error.WriteLine($"Stamp with Name '{stampId}' not found on page {pageNumber}.");
            return;
        }

        // Preserve the original stamp size while moving it to the new coordinates.
        Rectangle oldRect = stamp.Rect;
        double width  = oldRect.URX - oldRect.LLX;
        double height = oldRect.URY - oldRect.LLY;
        stamp.Rect = new Rectangle(xCoord, yCoord, xCoord + width, yCoord + height);

        // Save the updated PDF.
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Stamp '{stampId}' moved to ({xCoord},{yCoord}) on page {pageNumber}.");
        Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
    }
}
