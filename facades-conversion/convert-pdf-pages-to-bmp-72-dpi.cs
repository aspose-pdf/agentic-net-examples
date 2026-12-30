// Convert PDF Pages 3-6 to BMP Images at 72 DPI
//
// Loads a PDF, sets a 72 DPI resolution, and converts pages 3 through 6 to BMP images while
// automatically rendering form fields.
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
        const string outputFolder = "BmpPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document
        using (Document doc = new Document(inputPdf))
        {
            // NOTE: FormPresentationMode property was removed in recent Aspose.PDF versions.
            // Form fields are rendered automatically when the document is processed by an image device.
            // If you need to flatten the form (make fields part of the page content), you can set:
            // doc.FormFlattening = true;

            // Set the resolution to 72 DPI (used by the image device)
            var resolution = new Resolution(72);

            // BmpDevice does NOT implement IDisposable, so instantiate it once and reuse.
            var bmpDevice = new BmpDevice(resolution);

            // Convert pages 3 through 6 to BMP images
            for (int pageNumber = 3; pageNumber <= 6; pageNumber++)
            {
                using (var imageStream = new MemoryStream())
                {
                    // Render the page (form fields are rendered automatically)
                    bmpDevice.Process(doc.Pages[pageNumber], imageStream);

                    string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.bmp");
                    File.WriteAllBytes(outputPath, imageStream.ToArray());
                    Console.WriteLine($"Saved page {pageNumber} as BMP to '{outputPath}'.");
                }
            }
        }
    }
}
