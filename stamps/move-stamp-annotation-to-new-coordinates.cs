// Move a Stamp Annotation to New Coordinates on a PDF Page
//
// Shows how to locate a stamp annotation by its name on a specific page, reposition it to (500,500)
// while preserving its original size, and save the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!System.IO.File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        using (var doc = new Document(inputPath))
        {
            const int targetPageNumber = 5;
            if (targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            var page = doc.Pages[targetPageNumber];
            StampAnnotation stamp = null;

            // Find the stamp annotation with the required Name (Id is not a member of StampAnnotation)
            foreach (var annot in page.Annotations)
            {
                if (annot is StampAnnotation s && s.Name == "stampE")
                {
                    stamp = s;
                    break;
                }
            }

            if (stamp == null)
            {
                Console.Error.WriteLine("Stamp with Name 'stampE' not found on page 5.");
                return;
            }

            // Preserve the original size of the stamp
            var oldRect = stamp.Rect;
            double width = oldRect.URX - oldRect.LLX;
            double height = oldRect.URY - oldRect.LLY;

            // Move the stamp so its lower‑left corner is at (500, 500)
            stamp.Rect = new Rectangle(500, 500, 500 + width, 500 + height);

            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamp moved and PDF saved to '{outputPath}'.");
    }
}
