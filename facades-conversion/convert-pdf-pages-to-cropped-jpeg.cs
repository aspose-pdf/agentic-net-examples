// Convert PDF Pages 2-5 to JPEG Using CropBox
//
// Loads a PDF document and renders pages 2 through 5 as JPEG images, automatically using each
// page's CropBox as the coordinate reference.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "CroppedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document.
        Document pdfDocument = new Document(inputPdf);

        // Define the resolution and JPEG quality for the output images.
        Resolution resolution = new Resolution(150);
        // JpegDevice does NOT implement IDisposable, so do NOT use a using statement.
        // Quality is supplied via the constructor (second argument).
        JpegDevice jpegDevice = new JpegDevice(resolution, 90);

        // Convert pages 2 through 5 using the page's CropBox as the coordinate reference.
        // In the current Aspose.Pdf version the coordinate system is selected via the
        // PageInfo.CropBox property – there is no "CoordinateSystem" member.  The CropBox
        // is already part of the page definition, so we simply rely on it during rendering.
        for (int pageNumber = 2; pageNumber <= 5; pageNumber++)
        {
            // Ensure the page has a CropBox (if it is not defined Aspose.Pdf falls back to MediaBox).
            // No explicit property needs to be set; the renderer automatically respects the CropBox.
            var page = pdfDocument.Pages[pageNumber];

            string outputPath = Path.Combine(outputDir, $"Page_{pageNumber}.jpeg");

            // Render the specific page to a JPEG file.
            jpegDevice.Process(page, outputPath);
            Console.WriteLine($"Saved page {pageNumber} as JPEG to '{outputPath}'.");
        }
    }
}
