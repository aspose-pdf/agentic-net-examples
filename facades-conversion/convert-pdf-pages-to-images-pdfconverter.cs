// Convert PDF Pages 2-5 to PNG with 144 DPI
//
// Demonstrates loading a PDF, configuring PdfConverter with a 144 DPI resolution and a page range,
// then exporting pages 2‑5 as separate PNG images using PngDevice.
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
        const string outputDir = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document once – it will be reused for both the converter and the PNG export
        using (Document pdfDocument = new Document(inputPdf))
        {
            // PdfConverter implements IDisposable – ensure deterministic disposal
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the source PDF document
                converter.BindPdf(pdfDocument);

                // Set the conversion resolution to 144 DPI (Resolution is a class, not an int)
                converter.Resolution = new Aspose.Pdf.Devices.Resolution(144);

                // Production mode for form fields is the default; the enum may be unavailable in some versions
                // converter.FormPresentationMode = Aspose.Pdf.Facades.FormPresentationMode.Production;

                // Define the page range we are interested in (required for DoConvert to work correctly)
                converter.StartPage = 2;
                converter.EndPage   = 5;

                // Perform the conversion step – this applies the FormPresentationMode settings (if any)
                converter.DoConvert();
            }

            // Export the selected pages (2‑5) as individual PNG files using the concrete PngDevice
            var pngDevice = new PngDevice(new Aspose.Pdf.Devices.Resolution(144));
            for (int pageNumber = 2; pageNumber <= 5; pageNumber++)
            {
                string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.png");

                // Devices are not IDisposable; only dispose the stream
                using (FileStream outStream = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    pngDevice.Process(pdfDocument.Pages[pageNumber], outStream);
                }

                Console.WriteLine($"Saved page {pageNumber} as {outPath}");
            }
        }
    }
}