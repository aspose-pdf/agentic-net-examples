// Convert PDF Pages to TIFF Images with 72 DPI
//
// Demonstrates loading a PDF using PdfConverter, configuring a 72 DPI resolution, and converting
// each page to separate TIFF files for reduced file size.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "TiffPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable; ensure deterministic disposal
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF file
            converter.BindPdf(inputPdf);

            // Load the document to obtain the page count (required for EndPage)
            Document doc = new Document(inputPdf);

            // Configure the page range and resolution (72 DPI for smaller images)
            converter.StartPage = 1;
            converter.EndPage   = doc.Pages.Count; // convert all pages
            converter.Resolution = new Resolution(72);

            // Prepare the conversion
            converter.DoConvert();

            // Convert each page to a separate TIFF file
            for (int page = converter.StartPage; page <= converter.EndPage; page++)
            {
                string outPath = Path.Combine(outputDir, $"Page_{page}.tiff");
                // GetNextImage infers the format from the file extension
                converter.GetNextImage(outPath);
                Console.WriteLine($"Saved page {page} as TIFF → {outPath}");
            }

            // Release any resources held by the converter
            converter.Close();
        }
    }
}
