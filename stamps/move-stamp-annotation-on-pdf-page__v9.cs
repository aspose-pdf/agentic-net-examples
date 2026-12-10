// Move Stamp Annotation on PDF Page
//
// Demonstrates how to load a PDF, locate a stamp annotation on page 3, reposition it to new
// coordinates while preserving its size, and save the updated document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 3 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Get page 3
            Page page = doc.Pages[3];

            // Ensure the page has at least three stamp annotations (index 2)
            if (page.Annotations.Count <= 2)
            {
                Console.Error.WriteLine("Page 3 does not contain a stamp at index 2.");
                return;
            }

            // Retrieve the stamp annotation at index 2
            StampAnnotation stamp = page.Annotations[2] as StampAnnotation;
            if (stamp == null)
            {
                Console.Error.WriteLine("The annotation at index 2 is not a stamp.");
                return;
            }

            // Calculate the new rectangle keeping the original width/height
            double width = stamp.Rect.URX - stamp.Rect.LLX;
            double height = stamp.Rect.URY - stamp.Rect.LLY;
            double newLLX = 200; // new lower‑left X coordinate
            double newLLY = 300; // new lower‑left Y coordinate
            stamp.Rect = new Rectangle(newLLX, newLLY, newLLX + width, newLLY + height);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
