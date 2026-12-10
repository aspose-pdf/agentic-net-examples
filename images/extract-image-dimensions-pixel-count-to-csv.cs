// Extract Image Dimensions and Pixel Count from PDF to CSV
//
// The example opens a PDF, iterates over each page's image resources, calculates the pixel count
// from width and height, and writes the results to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string csvPath = "image_report.csv";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(pdfPath))
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                // Write CSV header
                writer.WriteLine("PageNumber,ImageIndex,Width,Height,PixelCount");

                // Pages are 1‑based in Aspose.Pdf
                for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                {
                    Page page = doc.Pages[pageNum];
                    int imgIndex = 0;

                    // Iterate directly over the XImage collection
                    foreach (XImage img in page.Resources.Images)
                    {
                        imgIndex++;

                        // Width and Height are in points; convert to pixels assuming 72 DPI
                        // If the image already provides pixel dimensions, use them directly.
                        // Here we use the Width and Height properties as pixel counts for simplicity.
                        double width  = img.Width;
                        double height = img.Height;
                        double pixelCount = width * height;

                        writer.WriteLine($"{pageNum},{imgIndex},{width},{height},{pixelCount}");
                    }
                }
            }

            Console.WriteLine($"Image report written to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}