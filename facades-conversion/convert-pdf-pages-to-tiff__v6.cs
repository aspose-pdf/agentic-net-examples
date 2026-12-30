// Convert PDF Pages to TIFF Images Using PdfConverter
//
// Shows how to bind a PDF with PdfConverter, start the conversion, and iterate through pages to
// save each page as an individual TIFF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "TiffPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        try
        {
            // PdfConverter is a facade for converting PDF pages to images.
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the source PDF file.
                converter.BindPdf(inputPdf);

                // Start the conversion process.
                converter.DoConvert();

                int pageNumber = 1;
                while (true)
                {
                    // Retrieve the next page as an image written to a memory stream.
                    using (MemoryStream imgStream = new MemoryStream())
                    {
                        // GetNextImage requires a destination stream and an image format.
                        // The overload with (Stream, ImageFormat) writes the image data to the stream.
                        converter.GetNextImage(imgStream, ImageFormat.Tiff);

                        if (imgStream.Length == 0)
                            break; // No more pages.

                        string outputPath = Path.Combine(outputFolder, $"page_{pageNumber}.tiff");
                        File.WriteAllBytes(outputPath, imgStream.ToArray());

                        Console.WriteLine($"Saved page {pageNumber} as TIFF: {outputPath}");
                        pageNumber++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
