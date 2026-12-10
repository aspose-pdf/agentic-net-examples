// Resize Page 5 of PDF to 400×600 Points
//
// The example loads a PDF, reads the dimensions of page five, changes its size to 400 × 600 points,
// and saves the result as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Resize5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least five pages (1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document contains fewer than 5 pages.");
                return;
            }

            // Retrieve page 5
            Page page = doc.Pages[5];

            // Get original dimensions (MediaBox defines the page rectangle)
            Aspose.Pdf.Rectangle originalRect = page.MediaBox;
            double originalWidth = originalRect.URX - originalRect.LLX;
            double originalHeight = originalRect.URY - originalRect.LLY;
            Console.WriteLine($"Original size: Width={originalWidth} pt, Height={originalHeight} pt");

            // Set new size to 400 x 600 points using PageInfo properties
            page.PageInfo.Width = 400;
            page.PageInfo.Height = 600;

            // Align the MediaBox with the new size (optional but keeps consistency)
            page.MediaBox = new Aspose.Pdf.Rectangle(0, 0, 400, 600);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page 5 resized and saved to '{outputPath}'.");
    }
}
