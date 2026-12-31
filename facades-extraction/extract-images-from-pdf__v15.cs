// Extract Images from PDF with PdfExtractor
//
// Demonstrates how to load a PDF file, extract all embedded images using Aspose.Pdf's PdfExtractor,
// and save each image to a designated folder.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputDir = "ImagesExtracted";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Create the output folder if it does not exist
        Directory.CreateDirectory(outputDir);

        try
        {
            // PdfExtractor implements IDisposable, so wrap it in a using block
            using (PdfExtractor extractor = new PdfExtractor())
            {
                // Load the PDF document
                extractor.BindPdf(pdfPath);

                // Extract all images from the document
                extractor.ExtractImage();

                int imageIndex = 1;
                // Iterate through each extracted image
                while (extractor.HasNextImage())
                {
                    string imagePath = Path.Combine(outputDir, $"Image_{imageIndex}.png");
                    // Save the current image to the specified file
                    extractor.GetNextImage(imagePath);
                    Console.WriteLine($"Saved image {imageIndex} to {imagePath}");
                    imageIndex++;
                }

                if (imageIndex == 1)
                {
                    Console.WriteLine("No images were found in the PDF.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error extracting images: {ex.Message}");
        }
    }
}