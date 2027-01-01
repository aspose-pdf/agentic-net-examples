// Extract Images from PDF using PdfExtractor
//
// Shows how to bind a PDF with Aspose.Pdf.Facades.PdfExtractor, iterate through all embedded
// images, and save each image as a PNG file to an output folder.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging; // for ImageFormat
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "ExtractedImages";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Source PDF not found: {inputPdf}");
            return;
        }

        // Create the output directory if it does not exist
        Directory.CreateDirectory(outputFolder);

        try
        {
            // PdfExtractor is the correct Facades class for extracting images.
            var extractor = new PdfExtractor();
            extractor.BindPdf(inputPdf);
            extractor.ExtractImage(); // prepares the image extraction pipeline

            int imageIndex = 0;
            while (extractor.HasNextImage())
            {
                imageIndex++;
                string outPath = Path.Combine(outputFolder, $"image{imageIndex}.png");
                // Save each image as PNG (any ImageFormat is allowed)
                extractor.GetNextImage(outPath, ImageFormat.Png);
            }

            extractor.Close();
            Console.WriteLine($"Extracted {imageIndex} image(s) to '{outputFolder}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
