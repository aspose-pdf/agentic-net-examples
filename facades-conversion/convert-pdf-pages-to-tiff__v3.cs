// Convert PDF Pages to TIFF Images with PdfConverter
//
// Shows how to load a PDF using PdfConverter, bind it, and convert every page to a TIFF file using
// the converter's default settings.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";
        const string outputDir = "TiffPages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable; ensure deterministic disposal
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the PDF file to the converter
            converter.BindPdf(pdfPath);

            // Start the conversion process with default settings
            converter.DoConvert();

            int pageNumber = 1;
            // Iterate through all generated images
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"page_{pageNumber}.tiff");
                // GetNextImage requires a destination stream and an ImageFormat.
                // Write the image directly to a file stream to avoid loading it into memory.
                using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    converter.GetNextImage(fs, ImageFormat.Tiff);
                }
                Console.WriteLine($"Saved page {pageNumber} as TIFF: {outPath}");
                pageNumber++;
            }
        }
    }
}
