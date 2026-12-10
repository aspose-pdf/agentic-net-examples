// Move Stamp Annotation by ID on a PDF Page
//
// The example loads a PDF, locates a stamp annotation with a specific identifier on a given page,
// moves it to new coordinates while preserving its size, and saves the updated document.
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
        const int    pageNumber = 15;
        const string stampId    = "stampO";
        const double newX       = 1500;
        const double newY       = 1500;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Ensure the requested page exists (pages are 1‑based)
            if (pageNumber < 1 || pageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {pageNumber} does not exist. Document has {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[pageNumber];

            // Find the stamp annotation with the given identifier.
            // Core API does not expose an Id property; we use the Title field as a surrogate.
            StampAnnotation targetStamp = null;
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is StampAnnotation stamp && stamp.Title == stampId)
                {
                    targetStamp = stamp;
                    break;
                }
            }

            if (targetStamp == null)
            {
                Console.Error.WriteLine($"Stamp with identifier '{stampId}' not found on page {pageNumber}.");
                return;
            }

            // Preserve the original width and height of the stamp.
            Aspose.Pdf.Rectangle oldRect = targetStamp.Rect;
            double width  = oldRect.URX - oldRect.LLX;
            double height = oldRect.URY - oldRect.LLY;

            // Move the stamp to the new coordinates (lower‑left corner at (newX, newY)).
            targetStamp.Rect = new Aspose.Pdf.Rectangle(newX, newY, newX + width, newY + height);

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamp moved and PDF saved to '{outputPath}'.");
    }
}