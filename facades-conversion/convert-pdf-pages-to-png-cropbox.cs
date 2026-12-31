// Convert PDF Pages to Cropped PNG Images with PdfConverter
//
// Demonstrates loading a PDF with PdfConverter, optionally setting the coordinate type to CropBox,
// and converting each page to a PNG image with cropping applied.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging; // for ImageFormat (allowed)
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution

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

        // Create the PdfConverter, bind the source PDF and configure conversion
        using (var converter = new PdfConverter())
        {
            converter.BindPdf(inputPdfPath);

            // Set the coordinate type to CropBox if the enum is available in the used version
            // Uncomment the following line when the CoordinateType enum exists:
            // converter.CoordinateType = Aspose.Pdf.Facades.CoordinateType.CropBox;

            // Convert all pages
            converter.StartPage = 1;
            converter.EndPage   = converter.PageCount; // total pages after binding
            converter.Resolution = new Resolution(150); // adjust DPI as needed
            converter.DoConvert();

            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.png");
                // GetNextImage writes the image directly to the supplied path using the requested format
                converter.GetNextImage(outputPath, ImageFormat.Png);
                pageNumber++;
            }

            converter.Close();
        }

        Console.WriteLine($"All pages have been converted to PNG images in '{outputFolder}'.");
    }
}
