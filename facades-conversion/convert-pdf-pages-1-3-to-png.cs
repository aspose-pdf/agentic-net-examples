// Convert PDF Pages 1-3 to PNG Images
//
// Shows how to load a PDF with PdfConverter, set EndPage to 3, and convert pages 1‑3 into separate
// PNG files using the default start page.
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
        const string inputPdf = "input.pdf";
        const string outputDir = "PagesAsPng";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable – wrap it in a using block
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF file (can be a path or a Document instance)
            converter.BindPdf(inputPdf);

            // Configure conversion – default start page is 1
            converter.StartPage = 1;          // explicit for clarity
            converter.EndPage   = 3;          // pages 1‑3 only
            converter.Resolution = new Resolution(150); // DPI, adjust as needed

            // Prepare the conversion
            converter.DoConvert();

            // Export each page as a PNG image
            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.png");
                // GetNextImage writes the image directly to the specified path using the chosen format
                converter.GetNextImage(outPath, ImageFormat.Png);
                Console.WriteLine($"Saved page {pageNumber} as PNG → {outPath}");
                pageNumber++;
            }

            // Release the PDF file
            converter.Close();
        }
    }
}
