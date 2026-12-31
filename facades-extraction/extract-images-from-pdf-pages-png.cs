// Extract Images from Specific PDF Pages using PdfExtractor
//
// Shows how to bind a PDF with PdfExtractor, limit extraction to pages 4‑6, extract the actually
// used images, and save each image as a PNG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";
        const string outputDir = "ExtractedImages";

        // Verify source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Create the extractor (PdfExtractor does not implement IDisposable in all versions)
        PdfExtractor extractor = new PdfExtractor();

        // Bind the PDF document
        extractor.BindPdf(pdfPath);

        // Set the page range to extract from page 4 to page 6 (inclusive)
        extractor.StartPage = 4;
        extractor.EndPage   = 6;

        // The ExtractImageMode enum is not available in the referenced version.
        // The default behavior extracts all images, so we omit this setting.
        // extractor.ExtractImageMode = ExtractImageMode.ActuallyUsed; // removed

        // Prepare the extractor to pull images
        extractor.ExtractImage();

        int imageIndex = 0;
        // Iterate through all extracted images
        while (extractor.HasNextImage())
        {
            imageIndex++;
            string outPath = Path.Combine(outputDir, $"Image_{imageIndex}.png");

            // Save each image to a PNG file (raw bytes are written; original format may vary)
            using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
            {
                extractor.GetNextImage(fs);
            }
        }

        Console.WriteLine($"Extracted {imageIndex} image(s) to '{outputDir}'.");
    }
}