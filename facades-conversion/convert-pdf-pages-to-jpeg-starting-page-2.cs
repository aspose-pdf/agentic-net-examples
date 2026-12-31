// Convert PDF Pages to JPEG Starting from Page 2
//
// Shows how to load a PDF with Aspose.Pdf.Facades.PdfConverter, set the start page to 2, and
// convert each subsequent page to a JPEG image using default settings.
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

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable – wrap in using for deterministic disposal
        using (PdfConverter converter = new PdfConverter())
        {
            // Load the PDF document
            converter.BindPdf(inputPdfPath);

            // Set the first page to convert (pages are 1‑based). Start from page 2.
            converter.StartPage = 2;
            // EndPage defaults to the last page, no need to set it explicitly.

            // Optional: set a resolution (default is 96 DPI). Adjust if needed.
            converter.Resolution = new Resolution(150);

            // Prepare the conversion. DoConvert takes no arguments.
            converter.DoConvert();

            // Loop through the selected page range and save each page as a JPEG image.
            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.jpg");
                // GetNextImage writes the image to the specified path using the given format.
                converter.GetNextImage(outputPath, ImageFormat.Jpeg);
                Console.WriteLine($"Saved page {pageNumber} as JPEG to '{outputPath}'.");
                pageNumber++;
            }

            // Release the PDF document from the converter
            converter.Close();
        }
    }
}
