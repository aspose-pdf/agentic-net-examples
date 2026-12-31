// Convert Specific PDF Page to GIF using PdfConverter
//
// Demonstrates loading a PDF with PdfConverter, restricting conversion to a single page, and saving
// that page as a GIF image.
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
        const string inputPdf  = "input.pdf";
        const string outputGif = "page2.gif";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // PdfConverter implements IDisposable, so wrap it in a using block.
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF document.
            converter.BindPdf(inputPdf);

            // Restrict conversion to page 2 only.
            converter.StartPage = 2;
            converter.EndPage   = 2;

            // Optional: set the resolution for the rasterized image.
            converter.Resolution = new Resolution(150);

            // Prepare the conversion.
            converter.DoConvert();

            // Write the single page to a GIF image.
            if (converter.HasNextImage())
            {
                converter.GetNextImage(outputGif, ImageFormat.Gif);
            }

            // Close the converter to release any internal resources.
            converter.Close();
        }

        Console.WriteLine($"Page 2 has been saved as GIF to '{outputGif}'.");
    }
}
