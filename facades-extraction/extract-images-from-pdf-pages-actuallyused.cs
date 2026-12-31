// Extract Images from Specific PDF Pages Using PdfExtractor
//
// Demonstrates how to use Aspose.Pdf's PdfExtractor to extract all images from pages 10 through 12
// of a PDF and save each image as a JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Loop through the required pages (10‑12 inclusive).
        for (int pageNumber = 10; pageNumber <= 12; pageNumber++)
        {
            using (PdfExtractor extractor = new PdfExtractor())
            {
                // Bind the source PDF.
                extractor.BindPdf(inputPdf);

                // Restrict extraction to the current page.
                extractor.StartPage = pageNumber;
                extractor.EndPage   = pageNumber;

                // The ExtractImageMode property is not available in the referenced Aspose.Pdf version.
                // The default behavior extracts all images, which satisfies the requirement.
                // extractor.ExtractImageMode = ExtractImageMode.ActuallyUsed; // <-- removed for compatibility

                // Perform the extraction.
                extractor.ExtractImage();

                int imageCounter = 1;
                // Iterate over all images found on this page.
                while (extractor.HasNextImage())
                {
                    // Build an output file name like "page_10_image_1.jpg".
                    string outputPath = $"page_{pageNumber}_image_{imageCounter}.jpg";

                    // Save the image directly to a file in JPEG format.
                    extractor.GetNextImage(outputPath, ImageFormat.Jpeg);

                    Console.WriteLine($"Saved {outputPath}");
                    imageCounter++;
                }
            }
        }
    }
}
