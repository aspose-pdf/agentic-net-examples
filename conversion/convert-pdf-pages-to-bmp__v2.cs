// Convert PDF Pages to BMP Images
//
// Demonstrates loading a PDF with Aspose.Pdf and rendering each page to a BMP image using BmpDevice
// at the default resolution.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // BmpDevice does NOT implement IDisposable – instantiate it once and reuse.
            BmpDevice bmpDevice = new BmpDevice(); // default resolution

            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= pdfDoc.Pages.Count; i++)
            {
                string outPath = Path.Combine(outputDir, $"Page_{i}.bmp");
                // The device writes to a stream via Process(page, stream)
                using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    bmpDevice.Process(pdfDoc.Pages[i], fs);
                }
            }
        }

        Console.WriteLine($"All pages saved as BMP images in '{outputDir}'.");
    }
}
