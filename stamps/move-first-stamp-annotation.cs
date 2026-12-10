// Move First Stamp Annotation on a PDF Page
//
// Shows how to load a PDF, locate the first stamp annotation on page 1, move it to new coordinates
// while keeping its original size, and save the updated document.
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

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF using the core Document API (no Facades)
        Document doc = new Document(inputPath);

        // Get the first page (pages are 1‑based)
        Page page = doc.Pages[1];

        // Find the first stamp annotation on the page (index 0)
        StampAnnotation stamp = null;
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation sa)
            {
                stamp = sa;
                break; // we only need the first stamp (index 0)
            }
        }

        if (stamp == null)
        {
            Console.Error.WriteLine("No stamp annotation found on page 1.");
        }
        else
        {
            // Preserve the original stamp size
            var oldRect = stamp.Rect;
            double width = oldRect.URX - oldRect.LLX;
            double height = oldRect.URY - oldRect.LLY;

            // Move the stamp to the new coordinates (100, 200)
            // Rectangle constructor: (llx, lly, urx, ury)
            stamp.Rect = new Rectangle(100, 200, 100 + width, 200 + height);
        }

        // Save the modified PDF
        doc.Save(outputPath);
        Console.WriteLine($"Stamp moved (if present) and saved to '{outputPath}'.");
    }
}
