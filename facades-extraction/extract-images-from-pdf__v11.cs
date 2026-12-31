// Extract Images from PDF using PdfExtractor
//
// Demonstrates how to use Aspose.Pdf's PdfExtractor to iterate through all images in a PDF, count
// them, and save each as a uniquely numbered JPG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // PdfExtractor implements IDisposable, so wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the source PDF document
            extractor.BindPdf(inputPdf);

            // Enable image extraction
            extractor.ExtractImage();

            int imageIndex = 0;

            // Iterate through all images in the PDF
            while (extractor.HasNextImage())
            {
                imageIndex++;

                // Build a unique file name for each image
                string imagePath = Path.Combine(outputFolder, $"image_{imageIndex}.jpg");

                // Save the current image to the file system
                // GetNextImage(string) writes the image directly to the specified path
                extractor.GetNextImage(imagePath);

                Console.WriteLine($"Saved image {imageIndex} to '{imagePath}'");
            }

            Console.WriteLine($"Total images extracted: {imageIndex}");
        }
    }
}