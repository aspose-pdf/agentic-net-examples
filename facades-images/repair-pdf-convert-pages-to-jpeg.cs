// Convert PDF Pages 2-4 to JPEG Images
//
// Demonstrates binding a PDF with PdfConverter, extracting pages 2 through 4, and saving each page
// as a separate JPEG image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging; // for ImageFormat
using Aspose.Pdf.Facades;   // PdfConverter
using Aspose.Pdf.Devices;   // Resolution

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputDir = "Images";

        // Verify source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // Convert pages 2 through 4 to separate JPEG images using PdfConverter
            for (int pageNumber = 2; pageNumber <= 4; pageNumber++)
            {
                string outputPath = Path.Combine(outputDir, $"Page_{pageNumber}.jpg");

                // PdfConverter implements IDisposable, so use a using block
                using (PdfConverter converter = new PdfConverter())
                {
                    converter.BindPdf(inputPdf);
                    converter.StartPage = pageNumber;
                    converter.EndPage   = pageNumber;
                    converter.Resolution = new Resolution(150); // 150 DPI – adjust as needed
                    converter.DoConvert();

                    // Save the rendered page as JPEG
                    converter.GetNextImage(outputPath, ImageFormat.Jpeg);
                    converter.Close();
                }

                Console.WriteLine($"Page {pageNumber} saved as {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
