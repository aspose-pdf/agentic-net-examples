// Extract Images from PDF to PNG using PdfExtractor
//
// Demonstrates how to use Aspose.Pdf's PdfExtractor to iterate through all images in a PDF,
// retrieve each into a memory stream, and save them as PNG files.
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

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // PdfExtractor implements IDisposable – wrap in using for deterministic cleanup
            using (PdfExtractor extractor = new PdfExtractor())
            {
                // Bind the PDF document to the extractor
                extractor.BindPdf(inputPdf);

                // Prepare extractor to retrieve images
                extractor.ExtractImage();

                int imageIndex = 1;

                // Iterate over all images in the PDF
                while (extractor.HasNextImage())
                {
                    // Retrieve each image into a memory stream
                    using (MemoryStream ms = new MemoryStream())
                    {
                        extractor.GetNextImage(ms);
                        ms.Position = 0; // Reset stream position before writing

                        // Define output PNG file path
                        string outPath = Path.Combine(outputDir, $"Image_{imageIndex}.png");

                        // Write the memory stream to a PNG file
                        using (FileStream file = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                        {
                            ms.CopyTo(file);
                        }

                        Console.WriteLine($"Saved image {imageIndex} to {outPath}");
                    }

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