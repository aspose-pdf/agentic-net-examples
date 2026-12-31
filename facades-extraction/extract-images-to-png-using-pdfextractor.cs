// Extract Images from PDF to PNG Files Using PdfExtractor
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfExtractor to extract all images from a PDF into
// memory streams and save them as sequential PNG files.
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
        const string outputDir = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Initialize the extractor and bind the PDF
        using (PdfExtractor extractor = new PdfExtractor())
        {
            extractor.BindPdf(inputPdf);
            extractor.ExtractImage();

            int imageIndex = 1;
            // Iterate through all extracted images
            while (extractor.HasNextImage())
            {
                // Store the image in a memory stream
                using (MemoryStream ms = new MemoryStream())
                {
                    extractor.GetNextImage(ms);
                    ms.Position = 0; // reset for reading

                    string outPath = Path.Combine(outputDir, $"image_{imageIndex}.png");

                    // Write the memory stream to a PNG file
                    using (FileStream file = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                    {
                        ms.CopyTo(file);
                    }

                    Console.WriteLine($"Saved: {outPath}");
                    imageIndex++;
                }
            }
        }
    }
}