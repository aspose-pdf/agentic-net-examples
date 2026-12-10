// Calculate Rotated Image Dimensions in PDF and Export to CSV
//
// The program opens a PDF, iterates through each image on every page, computes the bounding box
// dimensions after applying a rotation angle, and writes the original and rotated sizes to a CSV
// file.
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
        const string outputCsvPath = "image_dimensions.csv";
        const double rotationAngleDeg = 90; // rotation angle in degrees

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Prepare CSV header
            using (StreamWriter csvWriter = new StreamWriter(outputCsvPath, false))
            {
                csvWriter.WriteLine("PageNumber,ImageIndex,OriginalWidth,OriginalHeight,RotatedWidth,RotatedHeight,RotationAngleDeg");

                // Iterate pages (1‑based indexing)
                for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
                {
                    Page page = pdfDoc.Pages[pageNum];
                    int imageIndex = 0;

                    // Iterate all images on the page
                    foreach (XImage img in page.Resources.Images)
                    {
                        imageIndex++;

                        // Original dimensions (XImage.Width/Height are ints)
                        double origWidth = img.Width;
                        double origHeight = img.Height;

                        // Compute rotated bounding box dimensions using the rotation angle
                        double rad = rotationAngleDeg * Math.PI / 180.0;
                        double cos = Math.Abs(Math.Cos(rad));
                        double sin = Math.Abs(Math.Sin(rad));
                        double rotatedWidth = origWidth * cos + origHeight * sin;
                        double rotatedHeight = origWidth * sin + origHeight * cos;

                        // Write a CSV line
                        csvWriter.WriteLine($"{pageNum},{imageIndex},{origWidth},{origHeight},{rotatedWidth},{rotatedHeight},{rotationAngleDeg}");
                    }
                }
            }
        }

        Console.WriteLine($"Image rotation data saved to '{outputCsvPath}'.");
    }
}
