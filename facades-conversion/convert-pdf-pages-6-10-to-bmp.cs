// Convert PDF Pages 6-10 to BMP Images
//
// Shows how to load a PDF with PdfConverter, set a page range (pages 6 to 10), and convert each
// page to BMP images using the default resolution.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "BmpPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Use PdfConverter facade to convert pages to BMP images
        using (var converter = new PdfConverter())
        {
            // Bind the PDF document
            converter.BindPdf(inputPdf);

            // Set the page range to convert (pages 6‑10 inclusive)
            converter.StartPage = 6;
            converter.EndPage   = 10;

            // Use the default resolution (72 DPI). If a different resolution is required, set:
            // converter.Resolution = new Resolution(150);

            // Prepare the conversion – this must be called before retrieving images
            converter.DoConvert();

            // Iterate through the generated images. HasNextImage/GetNextImage write one image per page.
            int page = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"Page_{page}.bmp");
                // Save the current page as a BMP image
                converter.GetNextImage(outPath, ImageFormat.Bmp);
                Console.WriteLine($"Saved page {page} as BMP to '{outPath}'.");
                page++;
            }

            // Release resources held by the converter
            converter.Close();
        }
    }
}
