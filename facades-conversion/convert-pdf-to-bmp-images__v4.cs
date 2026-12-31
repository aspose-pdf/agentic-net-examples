// Convert PDF Pages to BMP Images
//
// Demonstrates loading a PDF, binding it to Aspose.Pdf.Facades.PdfConverter, and converting each
// page to a BMP image file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";
        const string outputDir = "BmpPages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Create the PdfConverter facade
        PdfConverter converter = new PdfConverter();

        try
        {
            // Bind the PDF document to the converter
            converter.BindPdf(pdfPath);

            // Prepare for conversion
            converter.DoConvert();

            // Convert each page to a BMP image
            for (int page = 1; page <= converter.PageCount; page++)
            {
                // GetNextImage now requires a destination stream (and optionally an ImageFormat)
                using (var ms = new MemoryStream())
                {
                    // Write the image of the current page into the memory stream as BMP
                    converter.GetNextImage(ms, ImageFormat.Bmp);
                    ms.Position = 0;

                    using (Image img = Image.FromStream(ms))
                    {
                        string outPath = Path.Combine(outputDir, $"page_{page}.bmp");
                        img.Save(outPath, ImageFormat.Bmp);
                        Console.WriteLine($"Saved {outPath}");
                    }
                }
            }
        }
        catch (TypeInitializationException)
        {
            // GDI+ is required for image conversion; this exception occurs on non‑Windows platforms
            Console.WriteLine("Image conversion requires GDI+ and is only supported on Windows.");
        }
        finally
        {
            // Finalize the converter
            converter.Close();
        }
    }
}
