// Convert PDF Page Range to JPEG Images
//
// Demonstrates loading a PDF, binding it to PdfConverter, configuring a page range (pages 3‑5), and
// converting each selected page to a JPEG file with a specific resolution and quality.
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
        const string inputPath = "input.pdf";
        const string outputDir = "OutputImages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Initialize the PdfConverter facade and bind the document
            PdfConverter converter = new PdfConverter();
            converter.BindPdf(pdfDoc);

            // Configure the page range to convert (pages are 1‑based)
            converter.StartPage = 3;
            converter.EndPage   = 5;

            // Create a JPEG device with desired resolution and quality via constructor
            JpegDevice jpegDevice = new JpegDevice(new Resolution(150), 90);

            // Iterate over the selected pages and render each to a JPEG file
            for (int pageNum = converter.StartPage; pageNum <= converter.EndPage; pageNum++)
            {
                string outPath = Path.Combine(outputDir, $"page_{pageNum}.jpg");
                using (FileStream outStream = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    // Render the specific page to the output stream
                    jpegDevice.Process(pdfDoc.Pages[pageNum], outStream);
                }
                Console.WriteLine($"Saved page {pageNum} as JPEG to {outPath}");
            }

            // Release resources held by the converter
            converter.Close();
        }
    }
}