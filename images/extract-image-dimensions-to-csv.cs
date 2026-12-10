// Extract Image Dimensions from PDF and Save to CSV
//
// Opens a PDF, iterates over each page's images, reads their width, height and resolution,
// estimates a size value, and writes the data to a CSV report.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputCsv = "image_report.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Prepare CSV file with a header line
            using (StreamWriter csv = new StreamWriter(outputCsv, false))
            {
                csv.WriteLine("PageNumber,ImageIndex,Width,Height,ResolutionX,EstimatedSize");

                // Pages are 1‑based in Aspose.Pdf
                for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                {
                    Page page = doc.Pages[pageNum];
                    int imgIdx = 0;

                    // Iterate over the XImage collection
                    foreach (XImage img in page.Resources.Images)
                    {
                        imgIdx++;

                        // Width and Height are in points; use a default DPI (72) because XImage does not expose ResolutionX directly.
                        double width = img.Width;          // points
                        double height = img.Height;        // points
                        double resX = 72;                  // default horizontal resolution (DPI)

                        // Simple size estimate: area (points) * horizontal resolution
                        double estimatedSize = width * height * resX;

                        // Write a CSV line
                        csv.WriteLine($"{pageNum},{imgIdx},{width},{height},{resX},{estimatedSize}");
                    }
                }
            }
        }

        Console.WriteLine($"Image report saved to '{outputCsv}'.");
    }
}
