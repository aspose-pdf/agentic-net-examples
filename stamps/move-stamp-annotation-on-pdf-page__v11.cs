// Move Stamp Annotation on PDF Page
//
// Demonstrates loading a PDF, locating a stamp annotation by its Name on a specific page, moving it
// to new coordinates by updating its rectangle, and saving the modified document.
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
        const int pageNumber = 6;
        const string stampId = "stampF";
        const double newX = 600;
        const double newY = 600;

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Load the PDF using the core API (no Facades)
        Document doc = new Document(inputPath);

        // Validate the requested page number
        if (pageNumber < 1 || pageNumber > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} is out of range. Document has {doc.Pages.Count} pages.");
            return;
        }

        Page page = doc.Pages[pageNumber];

        // Locate the stamp annotation by its Name (Id is not a member of StampAnnotation)
        StampAnnotation stamp = null;
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation s && s.Name == stampId)
            {
                stamp = s;
                break;
            }
        }

        if (stamp == null)
        {
            Console.Error.WriteLine($"Stamp with Name '{stampId}' not found on page {pageNumber}.");
            return;
        }

        // Move the stamp – keep its original size, change its lower‑left corner
        double width = stamp.Rect.Width;
        double height = stamp.Rect.Height;
        stamp.Rect = new Rectangle(newX, newY, newX + width, newY + height);

        // Save the updated PDF
        doc.Save(outputPath);

        Console.WriteLine($"Stamp '{stampId}' moved to ({newX},{newY}) on page {pageNumber}.");
        Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
    }
}
