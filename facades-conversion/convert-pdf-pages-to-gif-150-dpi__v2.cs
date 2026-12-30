// Convert PDF Pages 2‑4 to GIF with 150 DPI
//
// Demonstrates loading a PDF with PdfConverter, setting the CropBox (default), configuring a 150
// DPI resolution, and converting pages 2 through 4 to separate GIF images.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // For Resolution

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "GifPages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // PdfConverter implements IDisposable, so wrap it in a using block
            using (PdfConverter converter = new PdfConverter())
            {
                // Load the source PDF
                converter.BindPdf(inputPath);

                // NOTE: In recent Aspose.Pdf versions the CoordinateType property has been removed.
                // The converter now uses the CropBox by default, which matches the original intent.

                // Convert only pages 2‑4
                converter.StartPage = 2;
                converter.EndPage   = 4;

                // Set resolution to 150 DPI (moderate quality)
                converter.Resolution = new Resolution(150);

                // Perform the conversion – this prepares the internal image stream
                converter.DoConvert();

                // Save each page as a GIF image. GetNextImage infers the format from the file extension.
                for (int page = 2; page <= 4; page++)
                {
                    string outPath = Path.Combine(outputDir, $"Page_{page}.gif");
                    converter.GetNextImage(outPath);
                }
            }

            Console.WriteLine("Pages 2‑4 have been converted to GIF images.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
