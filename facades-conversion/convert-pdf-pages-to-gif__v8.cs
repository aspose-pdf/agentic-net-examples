// Convert PDF Pages to GIF Images Using PdfConverter
//
// Demonstrates loading a PDF with Aspose.Pdf.Facades.PdfConverter, iterating through its pages, and
// saving each page as a GIF image.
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
        // Input PDF file
        const string pdfPath = "input.pdf";
        // Directory where GIF images will be saved
        const string outputDir = "GifFrames";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable, so wrap it in a using block
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the PDF document to the converter
            converter.BindPdf(pdfPath);

            // Optional: set conversion options (e.g., resolution)
            // converter.Resolution = 300;

            // Initialize the conversion process
            converter.DoConvert();

            int pageNumber = 1;
            // Loop while there are more images (pages) to retrieve
            while (converter.HasNextImage())
            {
                // Get the next page as an image written to a memory stream
                using (var ms = new MemoryStream())
                {
                    // GetNextImage requires a destination stream (or file path)
                    converter.GetNextImage(ms);
                    ms.Position = 0; // rewind for reading

                    // Load the image from the stream
                    using (Image img = Image.FromStream(ms))
                    {
                        // Build the output file path
                        string outPath = Path.Combine(outputDir, $"page_{pageNumber}.gif");
                        // Save the image as GIF
                        img.Save(outPath, ImageFormat.Gif);
                        Console.WriteLine($"Saved GIF: {outPath}");
                    }
                }
                pageNumber++;
            }
        }

        Console.WriteLine("PDF to GIF conversion completed.");
    }
}
