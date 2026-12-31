// Extract Images from PDF and Save as PNG
//
// Demonstrates how to use Aspose.Pdf's PdfExtractor to extract all images defined in a PDF's
// resources and save each image as a PNG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging; // ImageFormat.Png
using Aspose.Pdf.Facades;
using Aspose.Pdf; // ExtractImageMode enum

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // PdfExtractor implements IDisposable, so wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the source PDF document
            extractor.BindPdf(inputPdf);

            // Extract only images that are defined in the PDF resources
            extractor.ExtractImageMode = ExtractImageMode.DefinedInResources;

            // Perform the extraction
            extractor.ExtractImage();

            int imageIndex = 1;
            // Iterate through all extracted images
            while (extractor.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"image_{imageIndex}.png");
                // Save the next image directly to a PNG file
                extractor.GetNextImage(outPath, ImageFormat.Png);
                Console.WriteLine($"Saved image {imageIndex} to '{outPath}'");
                imageIndex++;
            }
        }
    }
}
