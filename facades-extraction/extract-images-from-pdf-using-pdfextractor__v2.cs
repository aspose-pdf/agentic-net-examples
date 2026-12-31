// Extract Images from PDF Using PdfExtractor
//
// Shows how to bind a PDF with PdfExtractor, extract all images, and save each image as a
// sequentially named JPEG file.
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
        const string inputPdf = "input.pdf";
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Initialise the extractor and bind the PDF
            using (PdfExtractor extractor = new PdfExtractor())
            {
                extractor.BindPdf(inputPdf);

                // The ExtractImageMode property is not available in the referenced Aspose.Pdf version.
                // By default, ExtractImage() extracts all images, which satisfies the requirement.
                // extractor.ExtractImageMode = ExtractImageMode.ActuallyUsed; // removed for compatibility

                // Extract images from the bound PDF
                extractor.ExtractImage();

                int imageIndex = 1;
                while (extractor.HasNextImage())
                {
                    string imagePath = Path.Combine(outputFolder, $"image_{imageIndex}.jpg");
                    // Save each image as JPEG. The overload requires a System.Drawing.Imaging.ImageFormat.
                    extractor.GetNextImage(imagePath, ImageFormat.Jpeg);
                    imageIndex++;
                }

                Console.WriteLine($"Extracted {imageIndex - 1} image(s) to '{outputFolder}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}
