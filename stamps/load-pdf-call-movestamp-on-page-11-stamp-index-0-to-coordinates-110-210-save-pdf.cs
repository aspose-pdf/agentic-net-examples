// Load Pdf Call Movestamp On Page 11 Stamp Index 0 To Coordinates 110 210 Save Pdf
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 11 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 11)
            {
                Console.Error.WriteLine("The document contains fewer than 11 pages.");
                return;
            }

            // Get page 11
            Page page = doc.Pages[11];

            // Ensure the page contains at least one stamp annotation
            if (page.Annotations.Count == 0)
            {
                Console.Error.WriteLine("No annotations found on page 11.");
                return;
            }

            // Retrieve the first stamp annotation (index 0)
            StampAnnotation stamp = page.Annotations[0] as StampAnnotation;
            if (stamp == null)
            {
                Console.Error.WriteLine("The first annotation on page 11 is not a stamp.");
                return;
            }

            // Calculate the new rectangle keeping the original width and height
            double width = stamp.Rect.URX - stamp.Rect.LLX;
            double height = stamp.Rect.URY - stamp.Rect.LLY;
            // New lower‑left corner at (110, 210)
            stamp.Rect = new Rectangle(110, 210, 110 + width, 210 + height);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
