// Extract Images from PDF and Generate Image List
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfExtractor to extract all images from a PDF, save
// them as PNG files, and record each filename with its format in a text list.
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
        const string imagesDir  = "Images";
        const string listPath   = "ImageList.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(imagesDir);

        // Initialize the PdfExtractor (it implements IDisposable, so we can use a using block)
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the source PDF
            extractor.BindPdf(inputPdf);

            // The ExtractImageMode property is not available in the referenced Aspose.Pdf version.
            // Image extraction works with the default settings, so we simply call ExtractImage().
            extractor.ExtractImage();

            // Prepare the list file
            using (StreamWriter listWriter = new StreamWriter(listPath, false))
            {
                int imageIndex = 1;

                // Loop through all extracted images
                while (extractor.HasNextImage())
                {
                    // Build a unique filename for each image (using PNG as the output format)
                    string imageFileName = $"image_{imageIndex}.png";
                    string imagePath = Path.Combine(imagesDir, imageFileName);

                    // Save the next image – GetNextImage requires an ImageFormat argument
                    extractor.GetNextImage(imagePath, ImageFormat.Png);

                    // Determine the format from the file extension (PNG in this case)
                    string format = Path.GetExtension(imagePath).TrimStart('.').ToUpperInvariant();

                    // Write entry to the list file: "filename.ext - FORMAT"
                    listWriter.WriteLine($"{Path.GetFileName(imagePath)} - {format}");

                    imageIndex++;
                }
            }
        }

        Console.WriteLine($"Image extraction complete. List saved to '{listPath}'.");
    }
}
