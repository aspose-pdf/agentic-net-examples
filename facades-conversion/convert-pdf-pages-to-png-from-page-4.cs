// Convert PDF from Page 4 to PNG Images
//
// Demonstrates loading a PDF with Aspose.Pdf.Facades.PdfConverter, setting the start page to 4, and
// converting each page from page 4 to the end into separate PNG files.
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
        const string inputPdf  = "input.pdf";
        const string outputDir = "ConvertedPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // PdfConverter does not implement IDisposable, so we manage its lifetime manually.
        PdfConverter converter = new PdfConverter();
        try
        {
            // Load the PDF document.
            converter.BindPdf(inputPdf);

            // Set the page range: start at page 4, end at the last page.
            converter.StartPage = 4;
            converter.EndPage   = converter.PageCount; // last page

            // Optional: set the resolution for the rasterized images.
            converter.Resolution = new Resolution(150);

            // Prepare the conversion.
            converter.DoConvert();

            // Extract each page as a PNG image.
            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.png");
                converter.GetNextImage(outPath, ImageFormat.Png);
                Console.WriteLine($"Saved page {pageNumber} as PNG → {outPath}");
                pageNumber++;
            }
        }
        finally
        {
            // Release any resources held by the converter.
            converter.Close();
        }

        Console.WriteLine("PDF to PNG conversion completed.");
    }
}
