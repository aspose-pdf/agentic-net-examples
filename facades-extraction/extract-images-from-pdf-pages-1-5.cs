// Extract Images from Specific PDF Pages Using PdfExtractor
//
// Demonstrates extracting all images from pages 1‑5 of a PDF with PdfExtractor (default
// DefinedInResources mode) and saving each as a JPG file prefixed with the page number.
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
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // PdfExtractor implements IDisposable – wrap it in a using block.
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Load the source PDF.
            extractor.BindPdf(inputPdf);

            // The ExtractImageMode property is not available in the referenced Aspose.Pdf version.
            // The default behavior extracts all images, so we simply omit this setting.
            // extractor.ExtractImageMode = ExtractImageMode.DefinedInResources;

            // Extract images from pages 1 through 5 (inclusive).
            for (int page = 1; page <= 5; page++)
            {
                extractor.StartPage = page;
                extractor.EndPage   = page;

                // Perform the extraction for the current page.
                extractor.ExtractImage();

                int imageIndex = 1;
                // Iterate over all extracted images on this page.
                while (extractor.HasNextImage())
                {
                    string fileName = $"Page{page}_Image{imageIndex}.jpg";
                    string outputPath = Path.Combine(outputFolder, fileName);

                    // Save the image directly to file.
                    extractor.GetNextImage(outputPath);
                    Console.WriteLine($"Saved image to {outputPath}");
                    imageIndex++;
                }
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}
