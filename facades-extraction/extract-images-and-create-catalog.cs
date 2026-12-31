// Extract Images from PDF and Generate Catalog
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfExtractor to extract all images from a PDF, save
// them to a folder, and write their file names to an ImageCatalog.txt file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging; // for ImageFormat
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string outputDir  = "ExtractedImages";
        const string catalogPath = "ImageCatalog.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the directory for extracted images exists
        Directory.CreateDirectory(outputDir);

        // PdfExtractor implements IDisposable, so wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Load the PDF document
            extractor.BindPdf(inputPdf);

            // The ExtractImageMode property is not available in all versions of Aspose.Pdf.Facades.
            // Removing this assignment keeps the code compatible. ExtractImage() extracts all images by default.
            extractor.ExtractImage();

            // Create (or overwrite) the catalog file
            using (StreamWriter catalogWriter = new StreamWriter(catalogPath, false))
            {
                int index = 1;
                // Iterate through all extracted images
                while (extractor.HasNextImage())
                {
                    // Define a file name for each image
                    string imageFileName = $"image_{index}.png";

                    // Full path where the image will be saved
                    string imagePath = Path.Combine(outputDir, imageFileName);

                    // Save the extracted image to disk (specify the desired format)
                    extractor.GetNextImage(imagePath, ImageFormat.Png);

                    // Record the image file name in the catalog
                    catalogWriter.WriteLine(imageFileName);

                    index++;
                }
            }
        }

        Console.WriteLine($"Images extracted to '{outputDir}'. Catalog written to '{catalogPath}'.");
    }
}
