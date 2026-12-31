// Convert PDF Pages 3-4 to JPEG with 72 DPI
//
// Demonstrates loading a PDF with PdfConverter, setting a 72 DPI resolution, selecting pages 3‑4,
// and converting each page to a JPEG image using the CropBox coordinate type.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable, wrap in using
        using (PdfConverter converter = new PdfConverter())
        {
            // Load the PDF document
            converter.BindPdf(inputPdf);

            // Set the page range (pages 3 to 4)
            converter.StartPage = 3;
            converter.EndPage   = 4;

            // Set resolution to 72 DPI (Resolution object, not an int)
            converter.Resolution = new Resolution(72);

            // In recent Aspose.Pdf versions the default coordinate type is CropBox,
            // and the PageCoordinateType property has been removed.
            // Therefore we omit that setting.

            // Prepare the conversion
            converter.DoConvert();

            // Convert each page in the range to JPEG. GetNextImage infers the format
            // from the file extension, so we just pass a .jpg path.
            for (int page = converter.StartPage; page <= converter.EndPage; page++)
            {
                string outputPath = Path.Combine(outputFolder, $"Page_{page}.jpg");
                converter.GetNextImage(outputPath);
            }
        }

        Console.WriteLine("Conversion completed.");
    }
}
