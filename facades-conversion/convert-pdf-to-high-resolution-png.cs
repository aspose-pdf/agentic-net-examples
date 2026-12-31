// Convert PDF to High-Resolution PNG with Custom Font Support
//
// Loads a PDF, registers a custom TrueType font, sets a 300 DPI resolution, and converts each page
// to a PNG image using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "Images";
        const string customFontPath = "MyCustomFont.ttf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(customFontPath))
        {
            Console.Error.WriteLine($"Custom font not found: {customFontPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Register the custom font using the modern substitution API
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("MyCustomFont", customFontPath));

        // Load the PDF document
        Document pdfDocument = new Document(inputPdfPath);

        // Define a 300 DPI resolution for the output images
        Resolution resolution = new Resolution(300);

        // Convert each page to a PNG image using PngDevice (high‑DPI aware)
        for (int pageNumber = 1; pageNumber <= pdfDocument.Pages.Count; pageNumber++)
        {
            string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.png");
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
            {
                var pngDevice = new PngDevice(resolution);
                pngDevice.Process(pdfDocument.Pages[pageNumber], outStream);
            }
            Console.WriteLine($"Saved page {pageNumber} as PNG: {outputPath}");
        }

        Console.WriteLine("All pages have been converted to PNG images.");
    }
}
