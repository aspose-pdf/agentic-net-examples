// Retrieve and Rotate Page 9 Dimensions in PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting the width and height of page 9, rotating
// the page, and writing both the original and rotated dimensions to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "Page9Sizes.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 9 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The PDF contains fewer than 9 pages.");
                return;
            }

            // Retrieve page 9
            Page page = doc.Pages[9];

            // Capture original dimensions using the page rectangle
            Aspose.Pdf.Rectangle originalRect = page.Rect;
            double originalWidth  = originalRect.URX - originalRect.LLX;
            double originalHeight = originalRect.URY - originalRect.LLY;

            // Rotate the page 90 degrees clockwise using the correct enum
            page.Rotate = Rotation.on90;

            // After rotation the logical width/height are swapped
            double rotatedWidth  = originalHeight;
            double rotatedHeight = originalWidth;

            // Write both sizes to the text file
            using (StreamWriter writer = new StreamWriter(outputTxtPath))
            {
                writer.WriteLine($"Original size: {originalWidth} x {originalHeight}");
                writer.WriteLine($"Rotated size: {rotatedWidth} x {rotatedHeight}");
            }
        }

        Console.WriteLine($"Page 9 dimensions written to '{outputTxtPath}'.");
    }
}
