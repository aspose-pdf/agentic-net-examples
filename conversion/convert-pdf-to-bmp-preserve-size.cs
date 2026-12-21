// Convert PDF Pages to BMP Images Preserving Original Dimensions
//
// Demonstrates how to export each page of a PDF to a BMP image while keeping the original page size
// by using a 72 DPI resolution.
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
        const string outputDir = "BmpPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load PDF with deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // 72 DPI makes 1 point equal 1 pixel, preserving original dimensions
            var resolution = new Resolution(72);
            // BmpDevice can be created with just a Resolution; it will render each page
            // using the page's own size, which at 72 DPI matches the original dimensions.
            var bmpDevice = new BmpDevice(resolution);

            for (int i = 1; i <= pdfDoc.Pages.Count; i++)
            {
                Page page = pdfDoc.Pages[i];
                string outPath = Path.Combine(outputDir, $"Page_{i}.bmp");
                using (FileStream outStream = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    // Render the page to BMP
                    bmpDevice.Process(page, outStream);
                }
            }
        }

        Console.WriteLine($"PDF pages saved as BMP images in '{outputDir}'.");
    }
}
