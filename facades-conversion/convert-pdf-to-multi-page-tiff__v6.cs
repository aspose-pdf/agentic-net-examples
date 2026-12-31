// Convert PDF to Multi‑Page TIFF using PdfConverter
//
// Demonstrates loading a PDF with PdfConverter, setting resolution, converting the entire document
// to a single multi‑page TIFF file, and releasing resources with Close.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;          // PdfConverter
using Aspose.Pdf.Devices;          // Resolution

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outFolder = "TiffPages";
        // tiffPath cannot be const because it is built at runtime.
        string tiffPath = Path.Combine(outFolder, "output.tiff");

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Ensure the output directory exists.
        Directory.CreateDirectory(outFolder);

        // PdfConverter is the Facade class used for PDF‑to‑image conversion.
        // It works cross‑platform and does not depend on System.Drawing.
        PdfConverter converter = new PdfConverter();
        try
        {
            // Load and bind the source PDF.
            converter.BindPdf(pdfPath);

            // Optional: set the resolution (DPI) for the generated images.
            converter.Resolution = new Resolution(150);

            // Prepare the converter – required before any conversion call.
            converter.DoConvert();

            // Convert the whole document to a multi‑page TIFF file.
            // SaveAsTIFF creates a single TIFF that contains one page per image.
            converter.SaveAsTIFF(tiffPath);
            Console.WriteLine($"Saved TIFF: {tiffPath}");
        }
        finally
        {
            // Release all native resources allocated by the converter.
            converter.Close();
        }
    }
}
