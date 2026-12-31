// Convert PDF Pages to Separate TIFF Files
//
// Shows how to load a PDF with Aspose.Pdf.Facades.PdfConverter, bind it, and convert each page into
// an individual TIFF file named using the PDF base name and page number.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing.Imaging;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";

        // Verify source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {pdfPath}");
            return;
        }

        // Base name for output files (e.g., "document" from "document.pdf")
        string baseName = Path.GetFileNameWithoutExtension(pdfPath);

        // PdfConverter implements IDisposable – wrap in using for deterministic cleanup
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the PDF file to the converter
            converter.BindPdf(pdfPath);

            // Configure conversion (optional – you can adjust resolution, coordinate type, etc.)
            converter.Resolution = new Resolution(150); // 150 DPI, adjust as needed
            converter.StartPage = 1;
            converter.EndPage = converter.PageCount; // convert all pages

            // Prepare the conversion
            converter.DoConvert();

            // Loop through each generated image and save it as a separate TIFF file
            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outputPath = $"{baseName}_page_{pageNumber}.tiff";
                // GetNextImage writes the image to the specified path using the given format
                converter.GetNextImage(outputPath, ImageFormat.Tiff);
                Console.WriteLine($"Saved page {pageNumber} as {outputPath}");
                pageNumber++;
            }
        }
    }
}
