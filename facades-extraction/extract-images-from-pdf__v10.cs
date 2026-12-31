// Extract Images from PDF using PdfExtractor
//
// Shows how to use Aspose.Pdf's PdfExtractor to iterate through all images in a PDF and save each
// one with an incremental filename.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputDir = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // PdfExtractor implements IDisposable – wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the source PDF
            extractor.BindPdf(inputPdf);

            // Prepare the extractor to work with images
            extractor.ExtractImage();

            int imageIndex = 0;

            // Iterate over all images in the document
            while (extractor.HasNextImage())
            {
                // Increment the counter and build a unique file name
                string imagePath = Path.Combine(outputDir, $"image_{++imageIndex}.png");

                // Retrieve the current image and save it to the specified path
                extractor.GetNextImage(imagePath);
                Console.WriteLine($"Saved image {imageIndex} to '{imagePath}'");
            }

            if (imageIndex == 0)
            {
                Console.WriteLine("No images were found in the PDF.");
            }
        }
    }
}