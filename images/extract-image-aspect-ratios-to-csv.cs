// Extract Image Dimensions and Aspect Ratios from PDF to CSV
//
// Opens a PDF, iterates over each page's images, reads their width and height, computes the aspect
// ratio, and writes the results to a CSV file.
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
        const string outputCsvPath = "image_aspect_ratios.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Open the PDF document inside a using block for deterministic disposal.
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Prepare CSV file with a header row.
                using (StreamWriter csvWriter = new StreamWriter(outputCsvPath, false))
                {
                    csvWriter.WriteLine("PageNumber,ImageIndex,Width,Height,AspectRatio");

                    // Pages are 1‑based in Aspose.Pdf.
                    for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
                    {
                        Page page = pdfDoc.Pages[pageNum];
                        int imageIndex = 0;

                        // Iterate over all images used on the page.
                        foreach (XImage img in page.Resources.Images)
                        {
                            imageIndex++;

                            // Width and Height are in points (1/72 inch). They represent the image's
                            // intrinsic size; if you need the placed rectangle, you would inspect
                            // ImagePlacement objects. For this example we use the intrinsic size.
                            double width = img.Width;
                            double height = img.Height;

                            // Guard against division by zero.
                            double aspectRatio = height != 0 ? width / height : 0;

                            // Write a CSV line.
                            csvWriter.WriteLine($"{pageNum},{imageIndex},{width},{height},{aspectRatio}");
                        }
                    }
                }

                Console.WriteLine($"Image aspect ratios written to '{outputCsvPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}