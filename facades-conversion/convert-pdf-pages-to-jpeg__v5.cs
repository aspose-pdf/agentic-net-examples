// Convert PDF Pages to JPEG Images with PdfConverter
//
// Shows how to bind a PDF using PdfConverter, set conversion parameters, and export each page as a
// JPEG image, ensuring resources are released.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputDir = "Images";

        // Verify source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable in recent Aspose.Pdf versions, so we can use a using block.
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the PDF document
            converter.BindPdf(pdfPath);

            // Configure conversion parameters
            converter.StartPage = 1;
            converter.EndPage = converter.PageCount; // convert all pages
            converter.Resolution = new Resolution(150); // DPI
            // PageCoordinateType lives in the Aspose.Pdf namespace
            converter.CoordinateType = PageCoordinateType.CropBox; // optional, choose CropBox or MediaBox

            // Prepare the conversion
            converter.DoConvert();

            // Export each page as a JPEG image
            int page = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"Page_{page}.jpg");
                converter.GetNextImage(outPath, ImageFormat.Jpeg);
                Console.WriteLine($"Saved page {page} → {outPath}");
                page++;
            }

            // Explicitly release resources (also handled by using)
            converter.Close();
        }
    }
}
