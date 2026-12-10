// Resize PDF Page 10 Dimensions
//
// Demonstrates loading a PDF with Aspose.Pdf, accessing page 10, adjusting its width to 95% and
// height to 105% via PageInfo, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "sized10.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 10 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("The document has fewer than 10 pages.");
                return;
            }

            // Get the original size of page 10
            Page page = doc.Pages[10];
            double origWidth = page.PageInfo.Width;
            double origHeight = page.PageInfo.Height;

            // Compute the new size: 95% width, 105% height
            double newWidth = origWidth * 0.95;
            double newHeight = origHeight * 1.05;

            // Apply the new dimensions via the PageInfo object
            page.PageInfo.Width = newWidth;
            page.PageInfo.Height = newHeight;

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page 10 resized and saved to '{outputPath}'.");
    }
}
