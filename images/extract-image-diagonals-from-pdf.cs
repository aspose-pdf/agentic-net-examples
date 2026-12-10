// Extract Image Dimensions and Compute Diagonal from PDF
//
// Opens a PDF with Aspose.Pdf, iterates through each page's images, calculates the diagonal length
// using the image width and height, and exports the data to a CSV file.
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
        const string outputCsvPath = "image_diagonals.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPdfPath))
            using (StreamWriter csvWriter = new StreamWriter(outputCsvPath, false))
            {
                // Write CSV header
                csvWriter.WriteLine("Page,ImageIndex,Width,Height,Diagonal");

                // Iterate pages (1‑based indexing)
                for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                {
                    Page page = doc.Pages[pageNum];
                    int imageIdx = 0;

                    // Iterate images in the page's resources
                    foreach (XImage img in page.Resources.Images)
                    {
                        imageIdx++;

                        double width = img.Width;
                        double height = img.Height;
                        double diagonal = Math.Sqrt(width * width + height * height);

                        // Write values to CSV
                        csvWriter.WriteLine($"{pageNum},{imageIdx},{width},{height},{diagonal}");
                    }
                }
            }

            Console.WriteLine($"Image diagonal data saved to '{outputCsvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}