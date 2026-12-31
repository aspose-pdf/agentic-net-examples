// Convert PDF Pages to PNG Images with PdfConverter
//
// Shows how to load a PDF using Aspose.Pdf.Facades.PdfConverter, bind it, and convert each page to
// a PNG file named with its page number.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "Pages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        try
        {
            // PdfConverter implements IDisposable – wrap it in a using block.
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the source PDF document (by file path).
                converter.BindPdf(inputPdfPath);

                // Configure conversion parameters.
                converter.StartPage = 1;                                 // first page (1‑based)
                converter.EndPage = converter.PageCount;                // last page
                converter.Resolution = new Resolution(150);             // DPI – adjust as needed
                // Optional: choose which box to render (CropBox or MediaBox).
                // converter.CoordinateType = PageCoordinateType.CropBox;

                // Prepare the conversion.
                converter.DoConvert();

                // Loop through the generated images – one per page.
                int pageNumber = converter.StartPage;
                while (converter.HasNextImage())
                {
                    string outputPath = Path.Combine(outputFolder, $"page_{pageNumber}.png");
                    // GetNextImage writes the image directly to the file system.
                    converter.GetNextImage(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Saved page {pageNumber} as {outputPath}");
                    pageNumber++;
                }

                // Release resources held by the converter.
                converter.Close();
            }
        }
        catch (TypeInitializationException)
        {
            // GDI+ is required for image conversion; this exception occurs on non‑Windows platforms.
            Console.WriteLine("Image conversion requires GDI+ and is only supported on Windows.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
