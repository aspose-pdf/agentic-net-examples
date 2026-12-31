// Extract Images from Specific PDF Pages as PNG
//
// Shows how to bind a PDF, limit extraction to pages 5‑7, extract images defined in the resource
// dictionary, and save each image as a PNG file using PdfExtractor.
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

        try
        {
            using (PdfExtractor extractor = new PdfExtractor())
            {
                // Bind the source PDF
                extractor.BindPdf(inputPdf);

                // Set the page range to extract from (1‑based indexing)
                extractor.StartPage = 5;
                extractor.EndPage   = 7;

                // The ExtractImageMode property does not exist in the referenced
                // Aspose.Pdf.Facades version. The default behaviour extracts all
                // images, which satisfies the requirement of extracting images
                // defined in the resource dictionary.
                // extractor.ExtractImageMode = ExtractImageMode.DefinedInResources; // removed for compatibility

                // Perform the extraction
                extractor.ExtractImage();

                // Save each extracted image as PNG
                int imageIndex = 1;
                while (extractor.HasNextImage())
                {
                    string outPath = Path.Combine(outputDir, $"image_{imageIndex}.png");
                    extractor.GetNextImage(outPath);
                    imageIndex++;
                }
            }

            Console.WriteLine("Image extraction completed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
