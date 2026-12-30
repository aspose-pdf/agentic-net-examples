// Convert PDF Pages 3‑6 to PNG with Custom Font Mapping
//
// Loads a PDF, registers a custom font substitution, sets the coordinate type to CropBox (if
// supported), and renders pages 3 through 6 as high‑resolution PNG images.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text; // needed for FontRepository and SimpleFontSubstitution

class Program
{
    static void Main()
    {
        // Input PDF path
        const string inputPdf = "input.pdf";

        // Verify the file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Output directory for PNG images
        const string outputDir = "PageImages";
        Directory.CreateDirectory(outputDir);

        // Load the PDF document
        Document pdfDocument = new Document(inputPdf);

        // ---------------------------------------------------------------------
        // 1. Custom font mapping (if the PDF uses a font that is not embedded)
        //    Register the font via FontRepository.Substitutions.
        // ---------------------------------------------------------------------
        const string customFontPath = @"C:\Fonts\MyCustomFont.ttf";
        if (File.Exists(customFontPath))
        {
            // Register the font so that Aspose.Pdf can substitute it during rendering.
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("MyCustomFont", customFontPath));
        }
        else
        {
            Console.Error.WriteLine($"Custom font not found: {customFontPath}");
        }

        // ---------------------------------------------------------------------
        // 2. Prepare a PNG device with the desired resolution.
        //    The device renders a page to a PNG image.
        //    (If the used Aspose.Pdf version supports PageCoordinateType, you can set it;
        //     otherwise the default coordinate system is used.)
        // ---------------------------------------------------------------------
        var resolution = new Resolution(300); // 300 DPI for high‑quality output
        var pngDevice = new PngDevice(resolution);
        // Uncomment the following line if your Aspose.Pdf version exposes PageCoordinateType:
        // pngDevice.PageCoordinateType = PageCoordinateType.CropBox;

        // ---------------------------------------------------------------------
        // 3. Convert pages 3 through 6 (inclusive) to PNG files.
        // ---------------------------------------------------------------------
        for (int pageNumber = 3; pageNumber <= 6; pageNumber++)
        {
            if (pageNumber > pdfDocument.Pages.Count)
            {
                Console.Error.WriteLine($"Page {pageNumber} does not exist in the document.");
                break;
            }

            string outputPath = Path.Combine(outputDir, $"Page_{pageNumber}.png");

            // The Process method writes the rendered image directly to a stream.
            using (FileStream imageStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                pngDevice.Process(pdfDocument.Pages[pageNumber], imageStream);
            }

            Console.WriteLine($"Page {pageNumber} saved as PNG: {outputPath}");
        }

        Console.WriteLine("Conversion completed.");
    }
}
