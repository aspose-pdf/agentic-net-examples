// Convert PDF Pages to TIFF Images with PdfConverter
//
// Demonstrates loading a PDF with Aspose.Pdf.Facades.PdfConverter, binding it, starting conversion,
// and extracting each page as a TIFF file using ImageFormat.Tiff.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging; // ImageFormat enum lives here
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "TiffPages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        try
        {
            // PdfConverter implements IDisposable, so wrap it in a using block.
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the source PDF document.
                converter.BindPdf(inputPdfPath);

                // Start the conversion process.
                converter.DoConvert();

                int pageIndex = 1;
                // Retrieve each page as a TIFF image.
                while (converter.HasNextImage())
                {
                    string outputPath = Path.Combine(outputFolder, $"Page_{pageIndex}.tiff");
                    // GetNextImage expects a System.Drawing.Imaging.ImageFormat value.
                    converter.GetNextImage(outputPath, ImageFormat.Tiff);
                    Console.WriteLine($"Saved TIFF: {outputPath}");
                    pageIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
