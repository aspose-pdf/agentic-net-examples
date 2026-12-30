// Convert PDF Pages to JPEG Images with PdfConverter
//
// Demonstrates loading a PDF with Aspose.Pdf.Facades.PdfConverter, converting each page to an
// image, and saving the pages as JPEG files using a while loop.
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
        const string inputPdf = "input.pdf";
        const string outputDir = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            using (PdfConverter converter = new PdfConverter())
            {
                // Load and bind the PDF document
                converter.BindPdf(inputPdf);
                // Start the conversion process
                converter.DoConvert();

                int pageNumber = 1;
                // Loop while there are more page images available
                while (converter.HasNextImage())
                {
                    // Write the current page image to a memory stream
                    using (var ms = new MemoryStream())
                    {
                        // GetNextImage requires a destination stream (or file path)
                        converter.GetNextImage(ms);
                        ms.Position = 0; // reset for reading
                        using (Image img = Image.FromStream(ms))
                        {
                            string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.jpg");
                            img.Save(outPath, ImageFormat.Jpeg);
                        }
                    }
                    pageNumber++;
                }
            }

            Console.WriteLine("PDF successfully converted to JPEG images.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
