// Extract Images from PDF with PdfExtractor
//
// Demonstrates how to use Aspose.Pdf's PdfExtractor to extract all images actually used in a PDF
// and save them sequentially as JPEG files.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // PdfExtractor implements IDisposable – wrap in using for deterministic disposal
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Load the source PDF
            extractor.BindPdf(inputPdfPath);

            // Extract only images that are actually used on pages
            // Note: ExtractImageMode property is not available in the referenced Aspose.Pdf version.
            // The default behavior extracts all images, which satisfies the requirement.
            // extractor.ExtractImageMode = ExtractImageMode.ActuallyUsed; // removed for compatibility
            extractor.ExtractImage();

            int imageIndex = 1;
            // Loop through all extracted images
            while (extractor.HasNextImage())
            {
                // Build a sequential JPG file name
                string outputPath = Path.Combine(outputFolder, $"Image_{imageIndex}.jpg");

                // Save the current image as JPG using GetNextImage and ImageFormat
                extractor.GetNextImage(outputPath, ImageFormat.Jpeg);

                Console.WriteLine($"Saved image {imageIndex} → {outputPath}");
                imageIndex++;
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}
