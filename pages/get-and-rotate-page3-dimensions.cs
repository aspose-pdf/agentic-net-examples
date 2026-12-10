// Get and Rotate Page 3 Dimensions in a PDF
//
// The example opens a PDF, reads the width and height of page three, rotates the page 90°
// clockwise, and writes both the original and rotated dimensions to a text file.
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
        const string outputPath = "Page3Sizes.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least three pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document contains fewer than 3 pages.");
                return;
            }

            // Retrieve page three
            Page page = doc.Pages[3];

            // Store original dimensions
            double originalWidth = page.PageInfo.Width;
            double originalHeight = page.PageInfo.Height;

            // Rotate the page 90 degrees clockwise using the Rotation enum
            page.Rotate = Rotation.on90;

            // After rotation the stored PageInfo dimensions stay the same;
            // the visual dimensions are swapped (width ↔ height)
            double rotatedWidthStored = page.PageInfo.Width;
            double rotatedHeightStored = page.PageInfo.Height;
            double rotatedWidthVisual = originalHeight;
            double rotatedHeightVisual = originalWidth;

            // Write both original and rotated sizes to a text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Original Width: {originalWidth}");
                writer.WriteLine($"Original Height: {originalHeight}");
                writer.WriteLine($"Rotated Width (stored): {rotatedWidthStored}");
                writer.WriteLine($"Rotated Height (stored): {rotatedHeightStored}");
                writer.WriteLine($"Rotated Width (visual): {rotatedWidthVisual}");
                writer.WriteLine($"Rotated Height (visual): {rotatedHeightVisual}");
            }

            Console.WriteLine($"Page 3 dimensions written to {outputPath}");
        }
    }
}
