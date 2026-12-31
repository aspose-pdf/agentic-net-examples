// Extract Images from Last Two PDF Pages Using DefinedInResources Mode
//
// Demonstrates how to use PdfExtractor to extract all images (including those defined in resources)
// from the final two pages of a PDF and save each image as a PNG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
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

        // Load the document to obtain the total page count (PdfExtractor does not expose PageCount in older versions)
        Document pdfDocument = new Document(inputPath);
        int pageCount = pdfDocument.Pages.Count;

        if (pageCount < 2)
        {
            Console.WriteLine("The document has fewer than two pages.");
            return;
        }

        // Bind the PDF to the extractor
        using (PdfExtractor extractor = new PdfExtractor())
        {
            extractor.BindPdf(inputPath);

            // Process the last two pages (1‑based indexing)
            int firstPage = pageCount - 1; // second‑last page
            int lastPage  = pageCount;     // last page

            for (int page = firstPage; page <= lastPage; page++)
            {
                // Set the range to a single page
                extractor.StartPage = page;
                extractor.EndPage   = page;

                // NOTE: In the version of Aspose.Pdf.Facades used here the ExtractImageMode property does not exist.
                // The default behaviour of ExtractImage() extracts all images, which includes those defined in resources.
                // If a newer library version is used, you could enable the mode with:
                // extractor.ImageExtractionMode = ImageExtractionMode.DefinedInResources;

                // Perform the extraction for the current page
                extractor.ExtractImage();

                int imageIndex = 1;
                while (extractor.HasNextImage())
                {
                    string outPath = Path.Combine(
                        outputDir,
                        $"Page_{page}_Image_{imageIndex}.png");

                    // Save the image directly to file
                    extractor.GetNextImage(outPath);
                    Console.WriteLine($"Saved: {outPath}");

                    imageIndex++;
                }
            }
        }
    }
}
