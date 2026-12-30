// Convert Selected PDF Pages to TIFF with Specified Resolution
//
// Demonstrates loading a PDF with PdfConverter, setting DPI resolution before defining the page
// range, converting pages 2‑4, and saving them as a multi‑page TIFF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // Resolution struct lives here

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable – wrap in using for deterministic disposal
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF file
            converter.BindPdf(inputPdf);

            // Set the desired resolution BEFORE setting StartPage/EndPage
            // Resolution is expressed in DPI (dots per inch)
            converter.Resolution = new Resolution(300);

            // Define the page range to convert (e.g., pages 2 to 4)
            converter.StartPage = 2;
            converter.EndPage   = 4;

            // Perform the conversion. This prepares the internal image data.
            converter.DoConvert();

            // Save the selected pages as a multi‑page TIFF (cross‑platform, no System.Drawing)
            string tiffPath = Path.Combine(outputFolder, "SelectedPages.tiff");
            converter.SaveAsTIFF(tiffPath);
            Console.WriteLine($"Saved selected pages as TIFF to '{tiffPath}'.");
        }

        Console.WriteLine("Conversion completed.");
    }
}
