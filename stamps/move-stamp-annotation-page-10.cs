// Move Stamp Annotation on a PDF Page
//
// Demonstrates loading a PDF, locating the first stamp annotation on page 10, moving it to new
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

        // Load the PDF with the core Document class (no Facades).
        Document doc = new Document(inputPath);

        // Ensure the requested page exists (pages are 1‑based).
        if (doc.Pages.Count < 10)
        {
            Console.Error.WriteLine("The document does not contain page 10.");
            return;
        }

        // Get page 10.
        Page page = doc.Pages[10];

        // Find the first StampAnnotation on the page (index 0).
        StampAnnotation stamp = null;
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation sa)
            {
                stamp = sa;
                break; // index 0 – first stamp found.
            }
        }

        if (stamp == null)
        {
            Console.Error.WriteLine("No stamp annotation found on page 10.");
            return;
        }

        // Preserve the original stamp size while moving it to (550, 650).
        double width = stamp.Rect.Width;
        double height = stamp.Rect.Height;
        stamp.Rect = new Rectangle(550, 650, 550 + width, 650 + height);

        // Save the modified PDF.
        doc.Save(outputPath);
        Console.WriteLine($"Stamp moved and saved to '{outputPath}'.");
    }
}
