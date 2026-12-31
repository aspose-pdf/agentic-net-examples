// Extract Single Image from Specific PDF Page
//
// Shows how to bind a PDF, limit extraction to page 3, extract images, and save the first image as
// a JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";   // source PDF
        const string outputImagePath = "page3_image.jpg"; // extracted image

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // PdfExtractor implements IDisposable, so wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the PDF document
            extractor.BindPdf(inputPdfPath);

            // Restrict extraction to page 3 only (1‑based indexing)
            extractor.StartPage = 3;
            extractor.EndPage   = 3;

            // The ExtractImageMode property is not available in the referenced Aspose.Pdf version.
            // The default behavior extracts all images, so we simply call ExtractImage().
            // extractor.ExtractImageMode = ExtractImageMode.DefinedInResources; // removed for compatibility

            // Extract images from the specified page range
            extractor.ExtractImage();

            // Verify that at least one image was found
            if (!extractor.HasNextImage())
            {
                Console.WriteLine("No images found on page 3.");
                return;
            }

            // Save the first (and only) extracted image as JPEG
            extractor.GetNextImage(outputImagePath, ImageFormat.Jpeg);
            Console.WriteLine($"Image saved to '{outputImagePath}'.");
        }
    }
}
