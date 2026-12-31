// Extract Images from PDF and Save as PNG using PdfExtractor
//
// Demonstrates binding a PDF with PdfExtractor, extracting all embedded images, and saving each
// image as a PNG file with a sequential page prefix.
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
        const string inputPdf = "input.pdf";
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        try
        {
            using (PdfExtractor extractor = new PdfExtractor())
            {
                // Bind the source PDF
                extractor.BindPdf(inputPdf);

                // Extract images. The older Aspose.Pdf versions expose only the ExtractImage() method.
                // The ExtractImageMode property is not available, so we rely on the default extraction behavior.
                extractor.ExtractImage();

                int imageIndex = 1;
                // Iterate through all extracted images and save each as PNG.
                while (extractor.HasNextImage())
                {
                    string outPath = Path.Combine(outputFolder, $"Image_{imageIndex}.png");
                    // GetNextImage(string path, ImageFormat format) writes the image directly to disk.
                    extractor.GetNextImage(outPath, ImageFormat.Png);
                    Console.WriteLine($"Saved: {outPath}");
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
