// Move a Stamp Annotation on a PDF Page
//
// Shows how to load a PDF, locate a stamp annotation by its name on page 14, move it to new
// coordinates (1400,1400), and save the updated document.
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

        // Load the PDF with the core Document API
        var doc = new Document(inputPath);

        // Verify that page 14 exists (pages are 1‑based)
        if (doc.Pages.Count < 14)
        {
            Console.Error.WriteLine("The document has fewer than 14 pages.");
            return;
        }

        var page = doc.Pages[14];
        bool moved = false;

        // Locate the stamp annotation by its Name and change its rectangle
        foreach (var annotation in page.Annotations)
        {
            if (annotation is StampAnnotation stamp && stamp.Name == "stampN")
            {
                // Preserve the original width/height
                var width = stamp.Rect.Width;
                var height = stamp.Rect.Height;
                // Set new lower‑left corner to (1400,1400)
                stamp.Rect = new Rectangle(1400, 1400, 1400 + width, 1400 + height);
                moved = true;
                break;
            }
        }

        if (!moved)
        {
            Console.Error.WriteLine("Stamp with Name 'stampN' not found on page 14.");
        }

        // Save the modified PDF
        doc.Save(outputPath);
        Console.WriteLine($"Stamp moved and saved to '{outputPath}'.");
    }
}
