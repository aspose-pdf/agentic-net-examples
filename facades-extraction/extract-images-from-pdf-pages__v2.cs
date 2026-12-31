// Extract Images from Specific PDF Pages
//
// Demonstrates how to bind a PDF, limit extraction to pages 1‑3, extract all images, and save each
// image as a JPG file using Aspose.Pdf's PdfExtractor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "ExtractedImages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // PdfExtractor implements IDisposable – wrap in using for deterministic disposal
            using (PdfExtractor extractor = new PdfExtractor())
            {
                // Bind the source PDF file
                extractor.BindPdf(inputPath);

                // Set the page range (Aspose.Pdf uses 1‑based indexing)
                extractor.StartPage = 1;
                extractor.EndPage   = 3;

                // The ExtractImageMode property does not exist in the referenced version of Aspose.Pdf.
                // Image extraction is performed by calling ExtractImage() which extracts all images by default.
                // Therefore the line that set ExtractImageMode has been removed.

                // Extract images from the specified pages
                extractor.ExtractImage();

                int imageIndex = 1;
                // Iterate through all extracted images
                while (extractor.HasNextImage())
                {
                    string outPath = Path.Combine(outputDir, $"Image_{imageIndex}.jpg");
                    // GetNextImage writes the image directly to the file system
                    extractor.GetNextImage(outPath);
                    Console.WriteLine($"Saved image {imageIndex} → {outPath}");
                    imageIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
