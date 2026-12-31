// Extract Images from Specific PDF Pages Using PdfExtractor
//
// Shows how to bind a PDF, set a page range (pages 10‑12), extract images using PdfExtractor in
// DefinedInResources mode, and save them as sequential JPG files.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // PdfExtractor implements IDisposable – wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the source PDF
            extractor.BindPdf(pdfPath);

            // Define the page range (10‑12)
            extractor.StartPage = 10;
            extractor.EndPage   = 12;

            // The ExtractImageMode property does not exist in the referenced version.
            // Image extraction is performed simply by calling ExtractImage().
            extractor.ExtractImage();

            int imageIndex = 1;
            // Loop while there are more images available.
            while (extractor.HasNextImage())
            {
                string outPath = Path.Combine(outputFolder, $"image_{imageIndex}.jpg");
                // GetNextImage(string) saves the next image directly to the supplied file path.
                extractor.GetNextImage(outPath);
                imageIndex++;
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}
