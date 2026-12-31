// Convert PDF to High-Quality Multi-Page TIFF using PdfConverter
//
// Demonstrates loading a PDF with PdfConverter, setting a 200 DPI resolution, and converting all
// pages into a high-quality multi-page TIFF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // Resolution struct

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "TiffPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable – ensure deterministic disposal
        using (PdfConverter converter = new PdfConverter())
        {
            // Load and bind the PDF document
            converter.BindPdf(inputPdf);

            // Convert the whole document (all pages)
            converter.StartPage = 1;
            converter.EndPage   = converter.PageCount; // all pages

            // Set the desired resolution (200 DPI)
            converter.Resolution = new Resolution(200);

            // Perform the conversion
            converter.DoConvert();

            // Save all pages as a high‑quality multi‑page TIFF file
            string outPath = Path.Combine(outputDir, "AllPages.tiff");
            converter.SaveAsTIFF(outPath);
            Console.WriteLine($"All pages saved as {outPath}");
        }

        Console.WriteLine("Conversion completed.");
    }
}
