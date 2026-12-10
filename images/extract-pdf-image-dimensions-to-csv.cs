// Extract PDF Image Dimensions and Apply Scaling Factor
//
// Loads a PDF, iterates over each embedded image, calculates scaled dimensions using a factor, and
// writes the original and new sizes to a CSV file.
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
        const double scaleFactor = 0.5; // scaling factor to apply conceptually

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Load PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare CSV writer
            using (StreamWriter csvWriter = new StreamWriter(outputCsvPath))
            {
                // CSV header
                csvWriter.WriteLine("PageNumber,ImageIndex,OriginalWidth,OriginalHeight,NewWidth,NewHeight");

                // Iterate pages (1‑based indexing)
                for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                {
                    Page page = doc.Pages[pageNum];
                    int imageIndex = 0;

                    // Iterate images on the page
                    foreach (XImage img in page.Resources.Images)
                    {
                        imageIndex++;

                        double originalWidth = img.Width;
                        double originalHeight = img.Height;

                        // NOTE: XImage does not expose a Matrix property. The actual scaling
                        // of an embedded image must be performed via the content stream (XForm)
                        // or by replacing the image with a paragraph‑level Aspose.Pdf.Image.
                        // For the purpose of this task we only calculate the scaled dimensions.

                        double newWidth = originalWidth * scaleFactor;
                        double newHeight = originalHeight * scaleFactor;

                        // Write dimensions to CSV
                        csvWriter.WriteLine($"{pageNum},{imageIndex},{originalWidth},{originalHeight},{newWidth},{newHeight}");
                    }
                }
            }

            // Optional: save the PDF if you replace images via XForm or paragraph Image.
            // doc.Save("scaled_output.pdf");
        }

        Console.WriteLine($"Image dimension report written to '{outputCsvPath}'.");
    }
}
