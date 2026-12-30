// Convert PDF Pages to JPEG Images with PdfConverter
//
// Demonstrates loading a PDF with PdfConverter, setting a 96 dpi resolution, and converting every
// page to separate JPEG files using default settings.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable, so wrap it in a using block
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the PDF document to the converter
            converter.BindPdf(inputPdf);

            // Set the range of pages to convert (all pages)
            converter.StartPage = 1;
            converter.EndPage   = converter.PageCount;

            // Set the resolution (dots per inch) for image conversion
            converter.Resolution = new Resolution(96);

            // Prepare the conversion
            converter.DoConvert();

            // Iterate over all pages and save each as a JPEG image
            for (int pageNumber = 1; pageNumber <= converter.PageCount; pageNumber++)
            {
                string outputPath = Path.Combine(outputDir, $"Page_{pageNumber}.jpg");
                // GetNextImage saves the next page in the sequence; the format is inferred from the file extension
                converter.GetNextImage(outputPath);
            }
        }

        Console.WriteLine("All pages have been converted to JPEG images.");
    }
}
