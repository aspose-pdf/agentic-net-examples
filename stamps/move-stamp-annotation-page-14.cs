// Move First Stamp Annotation on Page 14
//
// Demonstrates loading a PDF, locating the first stamp annotation on page 14, moving it to new
// coordinates while preserving its size, and saving the updated document.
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

        // Load the PDF with the core Document API.
        Document doc = new Document(inputPath);

        // Ensure the requested page exists (pages are 1‑based).
        if (doc.Pages.Count < 14)
        {
            Console.Error.WriteLine("The document does not contain page 14.");
            return;
        }

        Page page = doc.Pages[14];

        // Find the first stamp annotation on the page (index 0).
        StampAnnotation stamp = null;
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation sa)
            {
                stamp = sa;
                break; // index 0 found
            }
        }

        if (stamp == null)
        {
            Console.Error.WriteLine("No stamp annotation found on page 14.");
            return;
        }

        // Move the stamp to the new lower‑left coordinates (140, 240).
        // Preserve the original width and height.
        Rectangle oldRect = stamp.Rect;
        double width = oldRect.URX - oldRect.LLX;
        double height = oldRect.URY - oldRect.LLY;
        stamp.Rect = new Rectangle(140, 240, 140 + width, 240 + height);

        // Save the modified PDF.
        doc.Save(outputPath);
        Console.WriteLine($"Stamp moved and saved to '{outputPath}'.");
    }
}
