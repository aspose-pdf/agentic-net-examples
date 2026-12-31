// Convert First Two PDF Pages to BMP Images
//
// Demonstrates loading a PDF with PdfConverter, limiting conversion to pages 1‑2, and saving each
// page as a BMP image using default conversion parameters.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "BmpPages";

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // PdfConverter does not implement IDisposable in all versions, manage manually
        var converter = new PdfConverter();
        try
        {
            // Bind the PDF document
            converter.BindPdf(inputPdf);

            // Define the page range: pages 1 through 2
            converter.StartPage = 1;   // first page (default is 1)
            converter.EndPage   = 2;   // stop after page 2

            // Optional: set resolution (default is 96 DPI). Adjust as needed.
            converter.Resolution = new Resolution(150);

            // Prepare the conversion – this must be called before retrieving images
            converter.DoConvert();

            // Retrieve each image sequentially
            int page = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outputPath = Path.Combine(outputDir, $"Page_{page}.bmp");
                // GetNextImage writes the image file using the specified format
                converter.GetNextImage(outputPath, ImageFormat.Bmp);
                Console.WriteLine($"Page {page} saved as BMP: {outputPath}");
                page++;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
        finally
        {
            // Release any resources held by the converter
            converter.Close();
        }
    }
}
