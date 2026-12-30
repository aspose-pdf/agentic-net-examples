// Convert PDF Pages 1-2 to Multi‑Page TIFF with Form Appearances
//
// Shows how to load a PDF, bind it to PdfConverter, set the page range and resolution, and convert
// pages 1‑2 into a multi‑page TIFF image that preserves form field appearances.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "pages_1_2.tiff";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Create a PdfConverter to render pages as images
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the document to the converter
                converter.BindPdf(doc);

                // Set the page range and resolution. The default conversion renders form field appearances.
                converter.StartPage = 1;
                converter.EndPage   = 2;
                converter.Resolution = new Resolution(300); // 300 DPI

                // Perform the conversion
                converter.DoConvert();

                // Save the selected pages as a multi‑page TIFF file
                converter.SaveAsTIFF(outputPath);
            }
        }

        Console.WriteLine($"Pages 1‑2 saved as TIFF to '{outputPath}'.");
    }
}
