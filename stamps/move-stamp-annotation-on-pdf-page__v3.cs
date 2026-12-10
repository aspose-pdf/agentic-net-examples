// Move a Stamp Annotation on a PDF Page
//
// Shows how to load a PDF, locate a stamp annotation on page 6, move it to new coordinates while
// preserving its size, and save the updated document.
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

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF using the core Document API (no Facades).
        using (Document doc = new Document(inputPath))
        {
            // Ensure the requested page exists (pages are 1‑based).
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document does not contain page 6.");
                return;
            }

            Page page = doc.Pages[6];

            // Ensure the stamp index is valid.
            if (page.Annotations.Count <= 2)
            {
                Console.Error.WriteLine("Page 6 does not contain a stamp at index 2.");
                return;
            }

            // The stamp is stored as a StampAnnotation in the Annotations collection.
            StampAnnotation stamp = page.Annotations[2] as StampAnnotation;
            if (stamp == null)
            {
                Console.Error.WriteLine("Annotation at index 2 is not a stamp.");
                return;
            }

            // Preserve the original stamp size while moving it to the new coordinates (350, 450).
            // Rectangle coordinates: LLX, LLY (lower‑left) and URX, URY (upper‑right).
            double width = stamp.Rect.URX - stamp.Rect.LLX;
            double height = stamp.Rect.URY - stamp.Rect.LLY;
            stamp.Rect = new Rectangle(350, 450, 350 + width, 450 + height);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamp moved and saved to '{outputPath}'.");
    }
}
