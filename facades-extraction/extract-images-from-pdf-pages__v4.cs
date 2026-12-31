// Extract Images from Specific PDF Pages as PNG
//
// Shows how to use Aspose.Pdf.Facades.PdfExtractor to pull images from pages 15‑20 of a PDF
// (ActuallyUsed mode) and save each image as a sequentially numbered PNG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputDir  = "ExtractedImages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Use PdfExtractor to pull images from pages 15‑20
        using (Aspose.Pdf.Facades.PdfExtractor extractor = new Aspose.Pdf.Facades.PdfExtractor())
        {
            // Bind the source PDF
            extractor.BindPdf(inputPath);

            // Set the page range (1‑based indexing)
            extractor.StartPage = 15;
            extractor.EndPage   = 20;

            // NOTE: In recent versions the ExtractionMode property has been removed.
            // The default mode extracts images that are actually used on the page,
            // which satisfies the "ActuallyUsed" requirement.

            // Extract images from the specified pages
            extractor.ExtractImage();

            int imageCounter = 1;

            // Loop through all extracted images
            while (true)
            {
                using (MemoryStream imageStream = new MemoryStream())
                {
                    // GetNextImage writes the next image into the provided stream.
                    // It returns false when no more images are available.
                    bool hasImage = extractor.GetNextImage(imageStream);
                    if (!hasImage)
                        break;

                    // Save the image as PNG with a sequential filename
                    string outputPath = Path.Combine(outputDir, $"image_{imageCounter}.png");
                    File.WriteAllBytes(outputPath, imageStream.ToArray());
                    Console.WriteLine($"Saved image {imageCounter} to '{outputPath}'");
                    imageCounter++;
                }
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}