// Convert Fifth PDF Page to PNG with Courier Font
//
// Demonstrates loading a PDF, substituting missing fonts with Courier, and rendering the fifth page
// to a PNG image at 200 DPI using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;          // PngDevice, Resolution
using Aspose.Pdf.Text;            // FontRepository, SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";   // source PDF
        const string outputPng = "page5.png";   // output image

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Register Courier as a fallback for common fonts that might be missing in the PDF.
        // This effectively makes Courier the "default" font during rendering.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Courier"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times-Roman", "Courier"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", "Courier"));

        // Load PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Ensure the PDF has at least 5 pages (1‑based indexing)
            if (pdfDoc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The PDF does not contain a fifth page.");
                return;
            }

            // Retrieve the fifth page (pages are 1‑based)
            Page page = pdfDoc.Pages[5];

            // Create a PNG device with 200 DPI resolution
            Resolution resolution = new Resolution(200);
            PngDevice pngDevice = new PngDevice(resolution);

            // Save the rendered page to a PNG file
            using (FileStream imageStream = new FileStream(outputPng, FileMode.Create))
            {
                pngDevice.Process(page, imageStream);
            }
        }

        Console.WriteLine($"Page 5 saved as PNG to '{outputPng}'.");
    }
}
