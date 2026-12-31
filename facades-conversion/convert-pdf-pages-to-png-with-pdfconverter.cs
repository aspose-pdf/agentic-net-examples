// Convert PDF Pages to PNG Images with PdfConverter
//
// Demonstrates loading a PDF, setting a page range and resolution, and converting the selected
// pages to PNG images using Aspose.Pdf's PdfConverter.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "OutputImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable – wrap it in a using block.
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF file.
            converter.BindPdf(inputPdf);

            // Set conversion range and resolution.
            converter.StartPage = 1;
            converter.EndPage   = 5;
            converter.Resolution = new Resolution(200); // DPI

            // Prepare the conversion.
            converter.DoConvert();

            // Convert each page to a PNG image.
            for (int page = converter.StartPage; page <= converter.EndPage; page++)
            {
                string outPath = Path.Combine(outputFolder, $"Page_{page}.png");
                // GetNextImage infers the image format from the file extension.
                converter.GetNextImage(outPath);
                Console.WriteLine($"Saved page {page} as PNG → {outPath}");
            }
        }
    }
}
