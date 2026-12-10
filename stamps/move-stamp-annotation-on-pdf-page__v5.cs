// Move Stamp Annotation on PDF Page
//
// Demonstrates locating a specific stamp annotation on a given page, moving it to new coordinates
// while preserving its size, and saving the updated PDF using Aspose.Pdf.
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

        // Validate that the requested page exists (pages are 1‑based).
        if (doc.Pages.Count < 13)
        {
            Console.Error.WriteLine("The document does not contain page 13.");
            return;
        }

        Page page = doc.Pages[13];
        const int stampIndex = 2; // 0‑based index of the stamp on the page
        int currentIndex = 0;
        StampAnnotation stampToMove = null;

        // Find the stamp annotation at the required index.
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation stamp)
            {
                if (currentIndex == stampIndex)
                {
                    stampToMove = stamp;
                    break;
                }
                currentIndex++;
            }
        }

        if (stampToMove == null)
        {
            Console.Error.WriteLine($"Stamp with index {stampIndex} not found on page 13.");
            return;
        }

        // Preserve the original stamp size while moving it to the new coordinates (130, 230).
        Rectangle oldRect = stampToMove.Rect;
        double width = oldRect.URX - oldRect.LLX;
        double height = oldRect.URY - oldRect.LLY;
        stampToMove.Rect = new Rectangle(130, 230, 130 + width, 230 + height);

        // Save the modified PDF.
        doc.Save(outputPath);
        Console.WriteLine($"Stamp moved and saved to '{outputPath}'.");
    }
}
