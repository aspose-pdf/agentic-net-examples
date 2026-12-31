// Convert PDF Pages to PNG with Original Page Numbers
//
// Demonstrates loading a PDF with Aspose.Pdf.Facades.PdfConverter, configuring conversion settings,
// and exporting each page as a PNG file while preserving the original page numbers in the file
// names.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "Pages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // Create and configure the PdfConverter
            using var converter = new PdfConverter();
            converter.BindPdf(inputPdf);

            // Set conversion parameters (all pages, 150 DPI, CropBox coordinates)
            converter.StartPage = 1;
            converter.EndPage = converter.PageCount; // convert every page
            converter.Resolution = new Resolution(150);
            converter.CoordinateType = PageCoordinateType.CropBox; // enum lives in Aspose.Pdf namespace

            // Prepare the conversion
            converter.DoConvert();

            // Export each page as a PNG file, preserving the original page number
            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.png");
                converter.GetNextImage(outPath, ImageFormat.Png);
                Console.WriteLine($"Saved page {pageNumber} → {outPath}");
                pageNumber++;
            }

            converter.Close();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
