// Rotate Page 6 of PDF and Retrieve Dimensions
//
// Demonstrates loading a PDF with Aspose.Pdf, rotating the sixth page by 90 degrees clockwise, and
// extracting the page width and height after rotation to write to a text file.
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
        const string outputInfoPath = "Rotated6Info.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            const int pageNumber = 6;
            if (doc.Pages.Count < pageNumber)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages; cannot rotate page {pageNumber}.");
                return;
            }

            // Rotate page 6 clockwise (90 degrees) using the correct API
            Page page = doc.Pages[pageNumber];
            page.Rotate = Rotation.on90; // 90° clockwise

            // Retrieve dimensions after rotation (in points)
            double width = page.PageInfo.Width;
            double height = page.PageInfo.Height;

            // Prepare info text
            string info = $"Page {pageNumber} rotated 90° clockwise.{Environment.NewLine}" +
                          $"Width: {width} pt{Environment.NewLine}" +
                          $"Height: {height} pt{Environment.NewLine}";

            // Write dimensions to text file
            File.WriteAllText(outputInfoPath, info);
        }

        Console.WriteLine($"Rotation applied and dimensions written to '{outputInfoPath}'.");
    }
}
