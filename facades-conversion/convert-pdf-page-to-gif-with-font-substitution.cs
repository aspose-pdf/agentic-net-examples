// Convert PDF Page to GIF with Font Substitution
//
// Demonstrates mapping missing fonts via FontRepository.Substitutions, loading a PDF, and rendering
// a specific page (page 6) to a GIF image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Text;               // FontRepository resides here
using Aspose.Pdf.Devices;            // Image conversion devices

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputGifPath = "page6.gif";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Map missing fonts to substitutes before the document is loaded.
        // Use FontRepository.Substitutions with SimpleFontSubstitution – works across Aspose.Pdf versions.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("TimesNewRomanPSMT", "Arial"));

        // Load the PDF.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the requested page exists.
            const int targetPageNumber = 6;
            if (pdfDoc.Pages.Count < targetPageNumber)
            {
                Console.Error.WriteLine($"PDF has only {pdfDoc.Pages.Count} pages; cannot render page {targetPageNumber}.");
                return;
            }

            // Render the page to a PNG stream using a device class (cross‑platform).
            using (MemoryStream pngStream = new MemoryStream())
            {
                // Resolution can be adjusted – 150 DPI is a good default.
                var pngDevice = new PngDevice(new Resolution(150));
                pngDevice.Process(pdfDoc.Pages[targetPageNumber], pngStream);
                pngStream.Position = 0;

                // Convert the PNG stream to a GIF using System.Drawing (Windows only).
                // Fully qualify the ambiguous Image and ImageFormat types.
                using (System.Drawing.Image sysImg = System.Drawing.Image.FromStream(pngStream))
                {
                    sysImg.Save(outputGifPath, System.Drawing.Imaging.ImageFormat.Gif);
                }
            }

            Console.WriteLine($"Page {targetPageNumber} saved as GIF to '{outputGifPath}'.");
        }
    }
}
