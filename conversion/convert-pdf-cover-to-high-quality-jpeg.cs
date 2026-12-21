// Convert PDF Cover Page to High-Quality JPEG
//
// Demonstrates how to load a PDF, extract its first page, and render it as a JPEG image with
// maximum quality (100) using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputJpeg = "cover.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Verify the document has at least one page
                if (doc.Pages.Count < 1)
                {
                    Console.Error.WriteLine("PDF contains no pages.");
                    return;
                }

                // Create a JPEG device with maximum quality (100) and a reasonable resolution
                // Quality is supplied via the constructor, not via a property.
                var jpegDevice = new JpegDevice(new Resolution(300), 100);

                // Render the first page to a file stream
                using (FileStream outStream = new FileStream(outputJpeg, FileMode.Create, FileAccess.Write))
                {
                    jpegDevice.Process(doc.Pages[1], outStream);
                }
            }

            Console.WriteLine($"Cover page saved as JPEG to '{outputJpeg}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
