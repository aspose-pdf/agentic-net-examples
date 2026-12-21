// Render PDF Page 9 to PNG at 300 DPI
//
// Demonstrates loading a PDF with Aspose.Pdf, rendering the ninth page to a PNG image at 300 DPI,
// and saving the result to a file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "page9.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            if (pdfDoc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The PDF does not contain page 9.");
                return;
            }

            // Create a concrete PNG device with 300 DPI resolution (devices are not IDisposable)
            var pngDevice = new PngDevice(new Resolution(300))
            {
                TransparentBackground = true // optional, makes background transparent
            };

            // Render page 9 to a memory stream
            using (MemoryStream imageStream = new MemoryStream())
            {
                pngDevice.Process(pdfDoc.Pages[9], imageStream);
                // Save the PNG bytes to the output file
                File.WriteAllBytes(outputPath, imageStream.ToArray());
            }
        }

        Console.WriteLine($"Page 9 rendered to PNG at 300 DPI: {outputPath}");
    }
}
