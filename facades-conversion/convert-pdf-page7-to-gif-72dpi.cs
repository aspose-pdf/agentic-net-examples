// Convert PDF Page 7 to GIF with CropBox at 72 DPI
//
// Loads a PDF, sets a custom CropBox on page 7, and converts that page to a GIF image using a 72
// DPI resolution.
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
        const string outputGif = "page7.gif";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document.
        Document pdfDocument = new Document(inputPdf);

        // Verify that page 7 exists.
        if (pdfDocument.Pages.Count < 7)
        {
            Console.Error.WriteLine("The PDF does not contain page 7.");
            return;
        }

        // Define the crop area (points, 1/72 inch) and assign it to the page's CropBox.
        // Rectangle(left, bottom, right, top)
        pdfDocument.Pages[7].CropBox = new Aspose.Pdf.Rectangle(0, 0, 200, 200);

        // Create a GIF device with the required DPI. Devices are not IDisposable, so no using block.
        GifDevice gifDevice = new GifDevice(new Resolution(72));

        // Convert only page 7 and save it as a GIF image.
        gifDevice.Process(pdfDocument.Pages[7], outputGif);

        Console.WriteLine($"Page 7 saved as GIF to '{outputGif}'.");
    }
}
