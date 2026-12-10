// Extract Image Dimensions and Areas from PDF to CSV
//
// Opens a PDF, iterates over each page's images, reads their width and height, computes the area,
// and writes the data to a CSV file.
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
        const string outputCsvPath = "image_areas.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        // Create the CSV file (overwrites if it exists)
        using (StreamWriter csvWriter = new StreamWriter(outputCsvPath, false))
        {
            // Write CSV header
            csvWriter.WriteLine("PageNumber,ImageIndex,Width,Height,Area");

            // Iterate over all pages (1‑based indexing is handled by the foreach)
            foreach (Page page in doc.Pages)
            {
                int imageIndex = 0;

                // Iterate over the XImage collection (not a dictionary)
                foreach (XImage img in page.Resources.Images)
                {
                    imageIndex++;

                    // Width and Height are in points (1 point = 1/72 inch)
                    double width = img.Width;
                    double height = img.Height;
                    double area = width * height;

                    // Write a CSV line for this image
                    csvWriter.WriteLine($"{page.Number},{imageIndex},{width},{height},{area}");
                }
            }
        }

        Console.WriteLine($"Image area data saved to '{outputCsvPath}'.");
    }
}