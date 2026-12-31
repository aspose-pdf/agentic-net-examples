// Convert PDF Pages to JPEG Images with PdfConverter
//
// Shows how to load a PDF using PdfConverter, bind it, and convert every page to a JPEG image with
// the default configuration.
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
        const string outputFolder = "PageImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // Use a using block so the converter is disposed automatically
        using (var converter = new PdfConverter())
        {
            // Bind the source PDF document
            converter.BindPdf(inputPdf);

            // Convert all pages (PdfConverter uses 1‑based indexing)
            converter.StartPage = 1;
            converter.EndPage   = converter.PageCount; // PageCount is read‑only after binding

            // Optional: set a custom resolution (default is 96 DPI). Omitted for default behaviour.
            // converter.Resolution = new Resolution(150);

            // Prepare the conversion – no arguments are required
            converter.DoConvert();

            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string imagePath = Path.Combine(outputFolder, $"page_{pageNumber}.jpg");
                // Write the current page as a JPEG image using the default settings
                converter.GetNextImage(imagePath, ImageFormat.Jpeg);
                pageNumber++;
            }

            // Explicitly close the converter (optional because of the using block)
            converter.Close();
        }
    }
}
