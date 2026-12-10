// Move Stamp Annotation on a PDF Page
//
// Demonstrates loading a PDF, locating a stamp annotation on page 7, moving it to new coordinates
// while preserving its size, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // for StampAnnotation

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 7 pages
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The document does not contain page 7.");
                return;
            }

            // Page indexing in Aspose.Pdf is 1‑based
            Page page = doc.Pages[7];

            // Verify that the page contains at least one stamp annotation
            if (page.Annotations == null || page.Annotations.Count == 0)
            {
                Console.Error.WriteLine("No stamp annotations found on page 7.");
                return;
            }

            // Retrieve the first stamp annotation (index 0)
            StampAnnotation stamp = page.Annotations[0] as StampAnnotation;
            if (stamp == null)
            {
                Console.Error.WriteLine("The first annotation on page 7 is not a stamp.");
                return;
            }

            // Preserve the original stamp size while moving it to (400, 500)
            double originalWidth = stamp.Rect.URX - stamp.Rect.LLX;
            double originalHeight = stamp.Rect.URY - stamp.Rect.LLY;
            stamp.Rect = new Rectangle(400, 500, 400 + originalWidth, 500 + originalHeight);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
