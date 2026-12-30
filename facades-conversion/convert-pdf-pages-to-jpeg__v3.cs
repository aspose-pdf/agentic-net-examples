// Convert PDF Pages to JPEG Images
//
// Demonstrates loading a PDF with Aspose.Pdf, creating a JPEG device, and converting each page to a
// separate JPEG file with sequential naming.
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
        const string outputDir = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF document
        Document pdfDocument = new Document(inputPdf);

        // Set desired resolution (DPI) for the output images
        Resolution resolution = new Resolution(150); // 150 DPI – adjust as needed

        // Create a JPEG device – this handles conversion without System.Drawing
        JpegDevice jpegDevice = new JpegDevice(resolution)
        {
            // Optional: control JPEG quality (0‑100) – property not available in all versions,
            // so it is omitted for compatibility. If your version supports it, you can set it here.
            // ImageQuality = 90
        };

        // Iterate through all pages (Aspose.Pdf uses 1‑based indexing)
        for (int pageNumber = 1; pageNumber <= pdfDocument.Pages.Count; pageNumber++)
        {
            string outputPath = Path.Combine(outputDir, $"page_{pageNumber}.jpg");

            // Convert the current page to JPEG and write directly to a file stream
            using (FileStream imageStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                jpegDevice.Process(pdfDocument.Pages[pageNumber], imageStream);
            }

            Console.WriteLine($"Saved: {outputPath}");
        }
    }
}
