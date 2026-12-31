// Convert PDF Pages to BMP Images with PdfConverter
//
// Shows how to bind a PDF to Aspose.Pdf.Facades.PdfConverter, convert each page to an image, and
// save the pages as BMP files.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "Images";

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Create the PdfConverter facade
        PdfConverter converter = new PdfConverter();

        // Bind the PDF document to the converter
        converter.BindPdf(inputPdf);

        // Start the conversion process
        converter.DoConvert();

        int pageNumber = 1;

        // Iterate through all generated images
        while (converter.HasNextImage())
        {
            // GetNextImage requires a destination stream (or file path).
            // We use a MemoryStream to keep everything in memory.
            using (var ms = new MemoryStream())
            {
                // Write the next image into the memory stream.
                converter.GetNextImage(ms);
                ms.Position = 0;

                // Load the image from the stream and save it as BMP.
                using (Image img = Image.FromStream(ms))
                {
                    string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.bmp");
                    img.Save(outPath, ImageFormat.Bmp);
                    Console.WriteLine($"Saved: {outPath}");
                }
            }
            pageNumber++;
        }

        // Release any resources held by the converter
        converter.Close();
    }
}
