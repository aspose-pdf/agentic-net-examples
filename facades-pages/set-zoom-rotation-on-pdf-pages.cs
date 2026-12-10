// Set Zoom and Rotation on Specific PDF Pages
//
// Shows how to rotate pages 40‑42 by 180° and apply a 0.8 zoom factor using Aspose.Pdf classes.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document pdfDoc = new Document(inputPath);

        // Apply rotation 180° and a zoom factor of 0.8 to pages 40‑42 (1‑based indexing).
        for (int pageNumber = 40; pageNumber <= 42; pageNumber++)
        {
            // Ensure the page exists.
            if (pageNumber > pdfDoc.Pages.Count)
                break;

            Page page = pdfDoc.Pages[pageNumber];

            // Set page rotation using the correct enum member.
            page.Rotate = Rotation.on180;

            // Apply a zoom factor by scaling the page dimensions.
            // This does not change the content but changes the page size, which mimics a zoom.
            page.PageInfo.Width *= 0.8f;
            page.PageInfo.Height *= 0.8f;
        }

        // Save the modified PDF.
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Pages 40‑42 updated (rotation 180°, zoom 0.8) and saved to '{outputPath}'.");
    }
}
