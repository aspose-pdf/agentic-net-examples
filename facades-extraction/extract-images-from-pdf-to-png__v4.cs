// Extract All Images from PDF as PNG using PdfExtractor
//
// Demonstrates how to bind a PDF with PdfExtractor, extract images from all pages using the default
// mode, and save each image as a PNG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputDir = "ExtractedImages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // PdfExtractor implements IDisposable – wrap it in a using block
            using (PdfExtractor extractor = new PdfExtractor())
            {
                // Bind the PDF document to the extractor
                extractor.BindPdf(pdfPath);

                // No page range is set – images will be extracted from all pages
                // Use the default extraction mode (no need to set ExtractImageMode explicitly)
                extractor.ExtractImage();

                int imageIndex = 1;
                // Iterate through all extracted images
                while (extractor.HasNextImage())
                {
                    string outPath = Path.Combine(outputDir, $"Image_{imageIndex}.png");
                    // Save the current image as PNG
                    extractor.GetNextImage(outPath, ImageFormat.Png);
                    Console.WriteLine($"Saved image {imageIndex} to {outPath}");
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
