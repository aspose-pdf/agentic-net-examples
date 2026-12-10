// Export PDF Image Height and Resolution Product to CSV
//
// The example opens a PDF using Aspose.Pdf, iterates over each image on every page, retrieves the
// image height, multiplies it by a vertical resolution (default 72 DPI), and writes the calculated
// values to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "image_metrics.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Open the PDF document inside a using block (lifecycle rule)
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Create/overwrite the CSV file inside a using block
            using (StreamWriter csvWriter = new StreamWriter(outputCsvPath, false))
            {
                // CSV header
                csvWriter.WriteLine("PageNumber,ImageIndex,Height,ResolutionY,Product");

                // Pages are 1‑based (global rule)
                for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
                {
                    Page page = pdfDoc.Pages[pageNum];
                    int imageIndex = 0;

                    // XImageCollection is enumerable; iterate directly (rule)
                    foreach (XImage img in page.Resources.Images)
                    {
                        imageIndex++;

                        // Retrieve image height (in points)
                        double height = img.Height;

                        // Aspose.Pdf XImage does not expose a ResolutionY property.
                        // The PDF coordinate system assumes 72 points per inch, so we use 72 DPI as the default vertical resolution.
                        // If a newer version provides ImageInfo with ResolutionY, you could replace the constant with that value.
                        double resY = 72.0;

                        // Compute product
                        double product = height * resY;

                        // Write a CSV line
                        csvWriter.WriteLine($"{pageNum},{imageIndex},{height},{resY},{product}");
                    }
                }
            }
        }

        Console.WriteLine($"Image metrics saved to '{outputCsvPath}'.");
    }
}
