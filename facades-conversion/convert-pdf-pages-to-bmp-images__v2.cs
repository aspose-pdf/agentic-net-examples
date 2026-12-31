// Convert PDF Pages to BMP Images
//
// Loads a PDF file, uses Aspose.Pdf.Facades.PdfConverter to iterate through each page and saves
// every page as a BMP image file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "BmpPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        try
        {
            // PdfConverter implements IDisposable, so wrap it in a using block
            using (PdfConverter converter = new PdfConverter())
            {
                // Load the PDF document
                converter.BindPdf(inputPdf);
                // Initialize the conversion process
                converter.DoConvert();

                int pageNumber = 1;
                // Loop while there are more pages to convert
                while (converter.HasNextImage())
                {
                    // Get the next page as a BMP image written to a memory stream
                    using (var ms = new MemoryStream())
                    {
                        converter.GetNextImage(ms, ImageFormat.Bmp);
                        string outPath = Path.Combine(outputFolder, $"page_{pageNumber}.bmp");
                        File.WriteAllBytes(outPath, ms.ToArray());
                        Console.WriteLine($"Saved page {pageNumber} as BMP to '{outPath}'.");
                    }
                    pageNumber++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
