// Convert PDF Pages to PNG Images
//
// Shows how to load a PDF with Aspose.Pdf, iterate through its pages, and render each page as a PNG
// file using the device‑based API.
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
        const string outputFolder = "PagesAsPng";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // Load the PDF document. The FormPresentationMode property does not exist in the
        // current Aspose.Pdf versions, so we simply load the document.
        using (Document doc = new Document(inputPdf))
        {
            // Use a PngDevice (device‑based API) to render each page to PNG.
            // The device works on all supported platforms and does not rely on System.Drawing.
            var resolution = new Resolution(150); // 150 DPI – adjust as needed
            var pngDevice = new PngDevice(resolution);

            for (int pageNumber = 1; pageNumber <= doc.Pages.Count; pageNumber++)
            {
                using (MemoryStream imgStream = new MemoryStream())
                {
                    // Render the current page into the memory stream as PNG.
                    pngDevice.Process(doc.Pages[pageNumber], imgStream);
                    imgStream.Position = 0; // reset for reading

                    string outPath = Path.Combine(outputFolder, $"Page_{pageNumber}.png");
                    File.WriteAllBytes(outPath, imgStream.ToArray());
                    Console.WriteLine($"Saved page {pageNumber} as PNG → {outPath}");
                }
            }
        }

        Console.WriteLine("All pages have been converted to PNG images.");
    }
}
