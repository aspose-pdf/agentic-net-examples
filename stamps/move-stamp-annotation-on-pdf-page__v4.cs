// Move Stamp Annotation on PDF Page
//
// Demonstrates loading a PDF, locating a specific stamp annotation on page 12, moving it to new
// coordinates while preserving its size, and saving the updated document.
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

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Verify the document has at least 12 pages (1‑based indexing)
                if (doc.Pages.Count < 12)
                {
                    Console.Error.WriteLine("Document contains fewer than 12 pages.");
                    return;
                }

                // Page indexing is 1‑based
                Page page = doc.Pages[12];

                // Find all stamp annotations on the page
                var stampAnnotations = new System.Collections.Generic.List<StampAnnotation>();
                foreach (var annotation in page.Annotations)
                {
                    if (annotation is StampAnnotation stamp)
                        stampAnnotations.Add(stamp);
                }

                // Ensure the requested stamp index exists (1‑based index as per the task description)
                const int requestedIndex = 1; // 1‑based
                if (stampAnnotations.Count < requestedIndex)
                {
                    Console.Error.WriteLine($"Page 12 does not contain a stamp at index {requestedIndex}.");
                    return;
                }

                // Get the stamp (convert to 0‑based for the list)
                StampAnnotation targetStamp = stampAnnotations[requestedIndex - 1];

                // Move the stamp to (120, 220) while preserving its size
                const double newX = 120.0;
                const double newY = 220.0;
                double width = targetStamp.Rect.Width;
                double height = targetStamp.Rect.Height;
                targetStamp.Rect = new Rectangle(newX, newY, newX + width, newY + height);

                // Save the modified document
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
