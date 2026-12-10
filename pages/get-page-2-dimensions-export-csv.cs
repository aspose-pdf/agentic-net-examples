// Get Page 2 Dimensions and Export to CSV
//
// Loads a PDF, reads the width and height of the second page, and writes those dimensions to a CSV
// file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string csvPath = "Page2Size.csv";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; page 2 is at index 2
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document has fewer than 2 pages.");
                return;
            }

            Page pageTwo = doc.Pages[2];

            // Retrieve page dimensions (points)
            double width = pageTwo.PageInfo.Width;
            double height = pageTwo.PageInfo.Height;

            // Write dimensions to CSV
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                // Header
                writer.WriteLine("Width,Height");
                // Values
                writer.WriteLine($"{width},{height}");
            }

            Console.WriteLine($"Page 2 size written to {csvPath}");
        }
    }
}