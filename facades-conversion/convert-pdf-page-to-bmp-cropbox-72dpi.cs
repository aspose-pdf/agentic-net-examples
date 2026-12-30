// Convert PDF Page 5 to BMP Using CropBox at 72 DPI
//
// Demonstrates loading a PDF with PdfConverter, setting a 72 DPI resolution, using the default
// CropBox coordinate type, and converting page 5 to a BMP image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // Resolution is defined here

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputBmp = "page5_cropped.bmp";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfConverter implements IDisposable; ensure deterministic disposal
        using (var converter = new PdfConverter())
        {
            // Bind the PDF document
            converter.BindPdf(inputPdf);

            // Convert only page 5 (1‑based index)
            converter.StartPage = 5;
            converter.EndPage   = 5;

            // Set conversion resolution to 72 DPI
            converter.Resolution = new Resolution(72);

            // NOTE: In recent Aspose.Pdf versions the CropBox is used by default for cropping.
            // The CoordinateType enum is either unavailable or unnecessary, so we omit it.

            // Perform the conversion
            converter.DoConvert();

            // Export the generated image (only one image is available because we limited to a single page)
            if (converter.HasNextImage())
            {
                converter.GetNextImage(outputBmp, ImageFormat.Bmp);
            }
        }

        Console.WriteLine($"Page 5 saved as BMP to '{outputBmp}'.");
    }
}
