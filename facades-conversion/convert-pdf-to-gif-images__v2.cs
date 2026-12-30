// Convert PDF Pages to GIF Images using PdfConverter
//
// Shows how to bind a PDF with Aspose.Pdf.Facades.PdfConverter, set conversion parameters, export
// each page as a GIF file, and properly close the converter.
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
        const string pdfPath = "input.pdf";
        const string outputFolder = "GifPages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        var converter = new PdfConverter();

        try
        {
            // Bind the PDF document.
            converter.BindPdf(pdfPath);

            // Configure conversion parameters.
            converter.StartPage = 1;
            converter.EndPage = converter.PageCount; // convert all pages
            converter.Resolution = new Resolution(150); // DPI – adjust as needed
            // Optional: choose which box to use for rendering
            // converter.CoordinateType = PageCoordinateType.CropBox;

            // Prepare the conversion.
            converter.DoConvert();

            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outPath = Path.Combine(outputFolder, $"Page_{pageNumber}.gif");
                // Write the current page as a GIF image.
                converter.GetNextImage(outPath, ImageFormat.Gif);
                Console.WriteLine($"Saved GIF: {outPath}");
                pageNumber++;
            }
        }
        finally
        {
            // Release all resources used by the converter.
            converter.Close();
        }
    }
}
