// Convert PDF Pages 1‑3 to BMP Images
//
// Demonstrates loading a PDF with PdfConverter, selecting a page range, and exporting each page as
// a BMP image file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "BmpPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        try
        {
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the source PDF file.
                converter.BindPdf(inputPdf);

                // Define the page range (1‑based indexing).
                converter.StartPage = 1;
                converter.EndPage   = 3;

                // Set the desired resolution (dots per inch).
                converter.Resolution = new Resolution(150);

                // Prepare the conversion.
                converter.DoConvert();

                // Export each page in the range as a BMP image.
                int pageNumber = converter.StartPage;
                while (converter.HasNextImage())
                {
                    string outputPath = Path.Combine(outputFolder, $"page_{pageNumber}.bmp");
                    converter.GetNextImage(outputPath, ImageFormat.Bmp);
                    Console.WriteLine($"Page {pageNumber} saved as BMP: {outputPath}");
                    pageNumber++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
