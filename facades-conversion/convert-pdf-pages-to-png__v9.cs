// Convert PDF Pages to PNG Images using PdfConverter
//
// Shows how to load a PDF with Aspose.Pdf.Facades.PdfConverter, set conversion options, export each
// page as a PNG image, and properly release resources.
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
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "Images";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable, so wrap it in a using block.
        using (var converter = new PdfConverter())
        {
            // Bind the source PDF file.
            converter.BindPdf(inputPdfPath);

            // Configure conversion settings.
            converter.StartPage = 1;
            converter.EndPage = converter.PageCount; // convert all pages
            converter.Resolution = new Resolution(150); // DPI – adjust as needed
            // converter.CoordinateType = PageCoordinateType.CropBox; // optional

            // Prepare the conversion.
            converter.DoConvert();

            // Export each page as a PNG image.
            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.png");
                converter.GetNextImage(outputPath, ImageFormat.Png);
                Console.WriteLine($"Saved page {pageNumber} as PNG to '{outputPath}'.");
                pageNumber++;
            }

            // Release resources held by the converter.
            converter.Close();
        }

        Console.WriteLine("All pages have been converted to PNG images.");
    }
}
