// Convert PDF Page to High-Resolution GIF
//
// Shows how to load a PDF with PdfConverter, set a 300 DPI resolution, extract page 7 as a TIFF,
// and then convert it to a GIF for crisp image output.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string tempTiff = "page7.tiff";   // temporary TIFF file
        const string outputGif = "page7.gif";   // final GIF output

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Bind the PDF and configure the PdfConverter.
        // ------------------------------------------------------------
        using (var converter = new PdfConverter())
        {
            // Load the source PDF.
            converter.BindPdf(pdfPath);

            // Convert only page 7 (Aspose uses 1‑based page numbers).
            converter.StartPage = 7;
            converter.EndPage   = 7;

            // High‑resolution output – 300 DPI for crisp details.
            converter.Resolution = new Resolution(300);

            // Prepare the conversion.
            converter.DoConvert();

            // Save the selected page as a single‑page TIFF.
            // PdfConverter supports TIFF natively; other formats (PNG, GIF) are not exposed.
            converter.SaveAsTIFF(tempTiff);
        }

        // ------------------------------------------------------------
        // 2. Convert the generated TIFF to GIF.
        // ------------------------------------------------------------
        using (var img = Image.FromFile(tempTiff))
        {
            img.Save(outputGif, ImageFormat.Gif);
        }

        // Optional: delete the temporary TIFF file.
        if (File.Exists(tempTiff))
            File.Delete(tempTiff);

        Console.WriteLine($"Page 7 has been saved as GIF: {outputGif}");
    }
}
