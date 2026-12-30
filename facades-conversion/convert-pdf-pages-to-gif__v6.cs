// Convert PDF Pages to GIF Images Using PdfConverter
//
// Shows how to load a PDF with PdfConverter, bind it, and convert every page to individual GIF
// files using default conversion parameters.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using Aspose.Pdf;               // Added for PageCoordinateType enum
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "GifPages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable – wrap it in a using block
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the PDF document to the converter
            converter.BindPdf(inputPdfPath);

            // Configure conversion parameters (default values can be adjusted as needed)
            converter.StartPage = 1;
            converter.EndPage = converter.PageCount;               // convert all pages
            converter.Resolution = new Resolution(150);            // DPI – default resolution
            converter.CoordinateType = PageCoordinateType.CropBox; // specify coordinate type

            // Prepare the conversion – no arguments are required
            converter.DoConvert();

            // Loop through the generated images and save each as a GIF
            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.gif");
                // GetNextImage writes the image to the specified path using the chosen format
                converter.GetNextImage(outputPath, ImageFormat.Gif);
                Console.WriteLine($"Saved page {pageNumber} as GIF → {outputPath}");
                pageNumber++;
            }

            // Unbind the PDF (optional, as disposing will clean up)
            converter.Close();
        }
    }
}
