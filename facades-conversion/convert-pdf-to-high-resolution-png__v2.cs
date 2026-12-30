// Convert PDF Pages to High‑DPI PNG Images with Custom Fonts
//
// The example loads a PDF using Aspose.Pdf, optionally registers custom fonts, sets a 300 DPI
// resolution, and converts each page to a PNG file with PngDevice.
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
        // Paths – adjust as needed
        const string pdfPath = "input.pdf";
        const string outputFolder = "PagesAsPng";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Register custom fonts (optional – add any font files you need)
        // Example: FontRepository.AddFontFile(@"C:\Fonts\MyCustomFont.ttf");
        // FontRepository.AddFontFolder(@"C:\MyFonts", true); // true = include subfolders

        // Load the PDF document
        var document = new Document(pdfPath);

        // Create a PNG device with the desired DPI (Resolution)
        var resolution = new Resolution(300); // 300 DPI – high quality
        var pngDevice = new PngDevice(resolution)
        {
            // Use the CropBox to avoid extra white margins (optional but common)
            CoordinateType = PageCoordinateType.CropBox
        };

        // Iterate over all pages (Aspose.Pdf uses 1‑based indexing)
        for (int pageNumber = 1; pageNumber <= document.Pages.Count; pageNumber++)
        {
            string outPath = Path.Combine(outputFolder, $"Page_{pageNumber}.png");
            // Process the page directly into a file stream – Process does not return an Image.
            using (var outStream = new FileStream(outPath, FileMode.Create, FileAccess.Write))
            {
                pngDevice.Process(document.Pages[pageNumber], outStream);
            }
            Console.WriteLine($"Saved page {pageNumber} as PNG → {outPath}");
        }

        Console.WriteLine("All pages have been converted to high‑DPI PNG images.");
    }
}
