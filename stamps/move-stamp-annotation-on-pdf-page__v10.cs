// Move Stamp Annotation on PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, locating a specific stamp annotation on page 15,
// moving it to new coordinates while preserving its size, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify that page 15 exists (pages are 1‑based)
            if (doc.Pages.Count < 15)
            {
                Console.Error.WriteLine("The document contains fewer than 15 pages.");
                return;
            }

            Page page = doc.Pages[15];

            // Retrieve all stamp annotations on the page
            var stampAnnotations = page.Annotations
                                        .OfType<StampAnnotation>()
                                        .ToList();

            // Ensure the requested stamp index exists (index is 0‑based here, matching the original 1‑based intent)
            int targetIndex = 1; // corresponds to the second stamp on the page
            if (stampAnnotations.Count <= targetIndex)
            {
                Console.Error.WriteLine($"Stamp index {targetIndex} does not exist on page 15.");
                return;
            }

            StampAnnotation stamp = stampAnnotations[targetIndex];

            // Preserve the original stamp size while moving it to (150, 250)
            var oldRect = stamp.Rect;
            double width = oldRect.URX - oldRect.LLX;
            double height = oldRect.URY - oldRect.LLY;
            stamp.Rect = new Rectangle(150, 250, 150 + width, 250 + height);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
