// Move Stamp Annotation on a PDF Page
//
// Shows how to load a PDF, locate a stamp annotation by its name on a specific page, move it to new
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
        const string stampId = "stampJ";
        const int pageNumber = 10;
        const double newX = 1000;
        const double newY = 1000;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF using the core Document API.
        Document doc = new Document(inputPath);

        if (pageNumber < 1 || pageNumber > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Invalid page number: {pageNumber}");
            return;
        }

        Page page = doc.Pages[pageNumber];

        // Locate the stamp annotation by its Name (Id is not a member of StampAnnotation).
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
            Console.Error.WriteLine($"Stamp with Id '{stampId}' not found on page {pageNumber}.");
            return;
        }

        // Preserve the original size and move the stamp to the new coordinates.
        double width = stamp.Rect.URX - stamp.Rect.LLX;
        double height = stamp.Rect.URY - stamp.Rect.LLY;
        stamp.Rect = new Rectangle(newX, newY, newX + width, newY + height);

        // Save the modified PDF.
        doc.Save(outputPath);
        Console.WriteLine($"Stamp '{stampId}' moved to ({newX}, {newY}) on page {pageNumber}. Saved as '{outputPath}'.");
    }
}
