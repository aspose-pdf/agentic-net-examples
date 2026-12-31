// Convert PDF Page 6 to TIFF at 72 DPI
//
// Shows how to load a PDF with PdfConverter, set a 72 DPI resolution, select page 6, and save it as
// a TIFF image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTiff = "page6.tiff";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfConverter implements IDisposable, so wrap it in a using block.
        using (PdfConverter converter = new PdfConverter())
        {
            // Load the PDF document.
            converter.BindPdf(inputPdf);

            // Convert only page 6.
            converter.StartPage = 6;
            converter.EndPage   = 6;

            // Set conversion resolution to 72 DPI.
            converter.Resolution = new Resolution(72);

            // Perform the conversion.
            converter.DoConvert();

            // Save the resulting page(s) as a TIFF image.
            // Since we limited the conversion to a single page, the file will contain only page 6.
            converter.SaveAsTIFF(outputTiff);
        }

        Console.WriteLine($"Page 6 saved as TIFF to '{outputTiff}'.");
    }
}
