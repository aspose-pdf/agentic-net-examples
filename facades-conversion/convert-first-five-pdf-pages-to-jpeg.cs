// Convert First Five PDF Pages to JPEG Images
//
// Demonstrates loading a PDF with PdfConverter, limiting the conversion to the first five pages,
// and saving each page as a JPEG image using default settings.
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
        const string inputPath = "input.pdf";
        const string outputDir = "Images";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the PDF document
            converter.BindPdf(inputPath);

            // Configure conversion – page range and resolution
            converter.StartPage = 1;
            converter.EndPage   = 5;
            converter.Resolution = new Resolution(150); // optional, default is 96 DPI

            // Prepare the conversion (no arguments)
            converter.DoConvert();

            // Write each page as a JPEG image
            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.jpg");
                converter.GetNextImage(outPath, ImageFormat.Jpeg);
                pageNumber++;
            }

            converter.Close();
        }

        Console.WriteLine("First five pages have been converted to JPEG images.");
    }
}
