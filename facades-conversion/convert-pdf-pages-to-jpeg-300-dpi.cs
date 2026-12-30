// Convert PDF Pages to High-Resolution JPEG Images
//
// Demonstrates loading a PDF with Aspose.Pdf, configuring a 300 DPI JpegDevice, and converting each
// page to a separate JPEG file.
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
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "OutputImages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the PDF document (Document implements IDisposable)
            using (Document pdfDocument = new Document(inputPdfPath))
            {
                // Create a JPEG device with 300 DPI resolution and 100% quality.
                // JpegDevice does NOT implement IDisposable, so we instantiate it once and reuse.
                JpegDevice jpegDevice = new JpegDevice(new Resolution(300), 100);

                int pageCount = pdfDocument.Pages.Count;

                for (int pageNumber = 1; pageNumber <= pageCount; pageNumber++)
                {
                    string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.jpg");

                    // Render the current page to a JPEG file.
                    using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        jpegDevice.Process(pdfDocument.Pages[pageNumber], outStream);
                    }
                }
            }

            Console.WriteLine($"All pages have been converted to JPEG images in '{outputFolder}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred during conversion: {ex.Message}");
        }
    }
}
