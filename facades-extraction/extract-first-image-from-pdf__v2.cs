// Extract First Image from PDF and Save as PNG
//
// Demonstrates loading a PDF with PdfExtractor, extracting images, and saving the first image as a
// PNG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing.Imaging; // ImageFormat.Png, etc.

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputImagePath = "FirstImage.png";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // PdfExtractor implements IDisposable, so wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the source PDF
            extractor.BindPdf(pdfPath);

            // The ExtractImageMode property does not exist in the referenced Aspose.Pdf version.
            // Image extraction is performed by calling ExtractImage(), which extracts all images by default.
            extractor.ExtractImage();

            // Verify that at least one image was found
            if (!extractor.HasNextImage())
            {
                Console.WriteLine("No images found in the PDF.");
                return;
            }

            // Save the first image as PNG
            extractor.GetNextImage(outputImagePath, ImageFormat.Png);
        }

        Console.WriteLine($"First image saved to '{outputImagePath}'.");
    }
}
