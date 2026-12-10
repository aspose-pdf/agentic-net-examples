// Move Stamp Annotation by ID on PDF Page
//
// Loads a PDF, locates a stamp annotation with a specific Name on page 1, moves it to new
// coordinates while preserving its size, and saves the updated document.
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
        const string stampId = "stampA"; // the Name of the stamp annotation
        const double newX = 100;
        const double newY = 100;

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF using the core Document API
        Document pdfDoc = new Document(inputPath);

        // Work only with page 1 as required
        Page page = pdfDoc.Pages[1];
        bool stampMoved = false;

        // Find the StampAnnotation whose Name matches the requested id
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation stamp && stamp.Name == stampId)
            {
                // Preserve original size
                var oldRect = stamp.Rect;
                double width = oldRect.URX - oldRect.LLX;
                double height = oldRect.URY - oldRect.LLY;

                // Set new position (lower‑left corner at newX,newY)
                stamp.Rect = new Rectangle(newX, newY, newX + width, newY + height);
                stampMoved = true;
                break; // stamp found, exit loop
            }
        }

        if (!stampMoved)
        {
            Console.Error.WriteLine($"Stamp with Name '{stampId}' not found on page 1.");
            return;
        }

        // Save the modified PDF
        pdfDoc.Save(outputPath);
        Console.WriteLine($"Stamp '{stampId}' moved to ({newX},{newY}) on page 1. Saved as '{outputPath}'.");
    }
}
