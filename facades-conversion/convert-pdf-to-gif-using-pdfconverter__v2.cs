// Convert PDF Pages to GIF Using PdfConverter
//
// Demonstrates loading a PDF with PdfConverter, converting each page to a temporary TIFF, and then
// saving it as a uniquely named GIF to avoid overwriting files.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // Added for Resolution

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
            // PdfConverter implements IDisposable; wrap in using for deterministic disposal
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the source PDF document
                converter.BindPdf(inputPath);

                // Set a reasonable resolution for image conversion (e.g., 150 DPI)
                converter.Resolution = new Resolution(150);

                // Retrieve total number of pages
                int pageCount = converter.PageCount;

                // Convert each page to a GIF image with a unique filename
                for (int page = 1; page <= pageCount; page++)
                {
                    // Configure the converter to process a single page
                    converter.StartPage = page;
                    converter.EndPage   = page;

                    // Prepare the conversion
                    converter.DoConvert();

                    // Save the page as a temporary TIFF (PdfConverter only supports TIFF directly)
                    string tempTiffPath = Path.Combine(outputDir, $"temp_page_{page}.tiff");
                    converter.SaveAsTIFF(tempTiffPath);

                    // Load the TIFF, then re‑save it as GIF with a unique name
                    using (Image img = Image.FromFile(tempTiffPath))
                    {
                        string uniqueFileName = $"page_{page}_{Guid.NewGuid():N}.gif";
                        string outputPath = Path.Combine(outputDir, uniqueFileName);
                        img.Save(outputPath, ImageFormat.Gif);
                        Console.WriteLine($"Saved GIF: {outputPath}");
                    }

                    // Clean up the temporary TIFF file
                    if (File.Exists(tempTiffPath))
                        File.Delete(tempTiffPath);
                }

                // Release resources held by the converter
                converter.Close();
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
