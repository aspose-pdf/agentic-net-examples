// Convert First Four PDF Pages to TIFF Images
//
// Shows how to load a PDF with PdfConverter, limit the conversion to pages 1‑4, and export each
// page as a separate TIFF file using the default workflow.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging; // ImageFormat for TIFF
using Aspose.Pdf.Facades;      // PdfConverter facade
using Aspose.Pdf.Devices;      // Resolution class

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "TiffPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputFolder);

        // Create a PdfConverter and bind the source PDF.
        var converter = new PdfConverter();
        converter.BindPdf(inputPdf);

        // Define the page range: first page to page 4.
        converter.StartPage = 1;   // default is 1, set explicitly for clarity
        converter.EndPage   = 4;

        // Optional: set resolution (dots per inch) for the rasterized images.
        converter.Resolution = new Resolution(150);

        // Prepare the conversion.
        converter.DoConvert();

        // Export each page in the range as a separate TIFF image.
        int pageNumber = converter.StartPage;
        while (converter.HasNextImage())
        {
            string outPath = Path.Combine(outputFolder, $"Page_{pageNumber}.tiff");
            // GetNextImage writes the rasterized page to the specified path using the given ImageFormat.
            converter.GetNextImage(outPath, ImageFormat.Tiff);
            pageNumber++;
        }

        // Release resources held by the converter.
        converter.Close();
    }
}
