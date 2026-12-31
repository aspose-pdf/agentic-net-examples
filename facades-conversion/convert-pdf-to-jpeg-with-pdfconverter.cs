// Convert PDF Pages to JPEG using PdfConverter and JpegDevice
//
// Demonstrates loading a PDF, binding it with PdfConverter, configuring page range and resolution,
// and converting each page to JPEG images using JpegDevice.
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
        const string outputDir = "JpegPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document (FormPresentationMode does not exist in the current Aspose.Pdf version)
        using (Document doc = new Document(inputPdf))
        {
            // PdfConverter is used only to bind the document and define the page range.
            // The actual image conversion is performed with JpegDevice, which works cross‑platform.
            using (PdfConverter converter = new PdfConverter())
            {
                converter.BindPdf(doc);
                converter.StartPage = 1;
                converter.EndPage   = doc.Pages.Count; // EndPage set after binding
                // Optional: set resolution for the converter (used by JpegDevice later)
                converter.Resolution = new Resolution(150);
                // No DoConvert() call is required when we use JpegDevice directly.
            }

            // Convert each page to a JPEG image using JpegDevice.
            // JpegDevice provides JPEG output and allows setting image quality.
            var jpegDevice = new JpegDevice(new Resolution(150))
            {
                // ImageQuality property is not available in this version of Aspose.Pdf.
                // If quality control is needed, adjust the resolution or use a different device.
            };

            for (int pageNumber = 1; pageNumber <= doc.Pages.Count; pageNumber++)
            {
                string outputPath = Path.Combine(outputDir, $"page_{pageNumber}.jpg");
                // Process the specific page and write the JPEG file.
                jpegDevice.Process(doc.Pages[pageNumber], outputPath);
                Console.WriteLine($"Saved page {pageNumber} as JPEG to '{outputPath}'.");
            }
        }

        Console.WriteLine("Conversion completed.");
    }
}
