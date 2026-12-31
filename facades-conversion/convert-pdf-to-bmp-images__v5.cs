// Convert PDF Pages to BMP Images with Aspose.Pdf
//
// Demonstrates loading a PDF document, configuring a BMP device, and converting each page to a BMP
// file saved in a dedicated output folder.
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
        const string inputPdfPath = "input.pdf";
        const string imagesFolder = "output_images";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the subdirectory exists for the BMP images
        Directory.CreateDirectory(imagesFolder);

        // Load the PDF document
        Document pdfDocument = new Document(inputPdfPath);

        // Configure the BMP device – resolution is set via the constructor
        var bmpDevice = new BmpDevice(new Resolution(300)); // 300 DPI

        // Convert each page to a BMP image and save to the target folder
        for (int pageNumber = 1; pageNumber <= pdfDocument.Pages.Count; pageNumber++)
        {
            string outputPath = Path.Combine(imagesFolder, $"page_{pageNumber}.bmp");
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                bmpDevice.Process(pdfDocument.Pages[pageNumber], outStream);
            }
        }

        Console.WriteLine($"Conversion completed. BMP images saved to '{imagesFolder}'.");
    }
}
