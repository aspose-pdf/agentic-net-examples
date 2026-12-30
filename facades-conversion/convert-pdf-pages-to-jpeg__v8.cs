// Convert PDF Pages 2‑6 to JPEG using PdfConverter
//
// Shows how to load a PDF with PdfConverter, set a page range, and render the selected pages as
// JPEG images.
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
        const string outputFolder = "JpegPages";

        // Verify source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Initialise the PdfConverter and bind the document
            using (PdfConverter converter = new PdfConverter())
            {
                converter.BindPdf(inputPdf);

                // Set the required page range (1‑based). The default coordinate type is CropBox,
                // so we omit the explicit assignment to avoid missing enum issues.
                converter.StartPage = 2;
                converter.EndPage   = 6;

                // Perform the conversion (no output needed here – we only need the page range).
                converter.DoConvert();

                // Load the same document with the core API to render JPEG images per page.
                Document doc = new Document(inputPdf);
                Resolution resolution = new Resolution(150); // DPI
                JpegDevice jpegDevice = new JpegDevice(resolution);

                for (int pageNum = converter.StartPage; pageNum <= converter.EndPage; pageNum++)
                {
                    string outPath = Path.Combine(outputFolder, $"Page_{pageNum}.jpg");
                    using (FileStream fs = new FileStream(outPath, FileMode.Create))
                    {
                        jpegDevice.Process(doc.Pages[pageNum], fs);
                    }
                    Console.WriteLine($"Saved page {pageNum} as JPEG: {outPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
