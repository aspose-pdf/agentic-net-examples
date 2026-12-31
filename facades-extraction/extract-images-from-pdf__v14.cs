// Extract Images from PDF using PdfExtractor
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfExtractor to extract all images from a PDF and save
// them as PNG files in a designated folder.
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
        const string imagesDir = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(imagesDir);

        // Extract images using PdfExtractor
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Load the PDF document
            extractor.BindPdf(inputPdf);

            // Enable image extraction
            extractor.ExtractImage();

            int imageIndex = 1;
            while (extractor.HasNextImage())
            {
                // Retrieve the next image into a memory stream
                using (MemoryStream imgStream = new MemoryStream())
                {
                    extractor.GetNextImage(imgStream);
                    imgStream.Position = 0; // Reset for reading

                    string outputPath = Path.Combine(imagesDir, $"Image{imageIndex}.png");

                    // Save the image bytes to a PNG file
                    using (FileStream file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        imgStream.CopyTo(file);
                    }

                    Console.WriteLine($"Saved: {outputPath}");
                }

                imageIndex++;
            }

            if (imageIndex == 1)
                Console.WriteLine("No images found in the PDF.");
        }
    }
}