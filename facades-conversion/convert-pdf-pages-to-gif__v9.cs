// Convert PDF to GIF Images with Custom Font Support
//
// Demonstrates loading a PDF with PdfConverter, configuring page range and resolution, registering
// a custom TrueType font, and converting each page to separate GIF images.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text; // FontRepository and SimpleFontSubstitution
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string outputFolder   = "GifPages";
        const string customFontPath = @"C:\Fonts\MyCustomFont.ttf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable – wrap in using for deterministic cleanup
        using (var converter = new PdfConverter())
        {
            // Bind the source PDF file
            converter.BindPdf(inputPdfPath);

            // Configure page range BEFORE conversion starts (required by the API)
            converter.StartPage = 1;
            converter.EndPage   = converter.PageCount; // convert all pages

            // Optional: set resolution for better image quality
            converter.Resolution = new Resolution(150);

            // Register custom font(s) that may be required during conversion.
            // In recent Aspose.Pdf versions FontRepository.AddFont was removed.
            // Use FontRepository.Substitutions with SimpleFontSubstitution instead.
            if (File.Exists(customFontPath))
            {
                FontRepository.Substitutions.Add(
                    new SimpleFontSubstitution("MyCustomFont", customFontPath));
            }

            // Prepare the conversion – DoConvert must be called after all properties are set.
            converter.DoConvert();

            // Loop through the generated images. HasNextImage/GetNextImage write one image per page.
            int pageNumber = converter.StartPage;
            while (converter.HasNextImage())
            {
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.gif");
                converter.GetNextImage(outputPath, ImageFormat.Gif);
                Console.WriteLine($"Saved page {pageNumber} as GIF → {outputPath}");
                pageNumber++;
            }

            // Release resources explicitly (optional – using will also call Dispose)
            converter.Close();
        }

        Console.WriteLine("Conversion completed.");
    }
}
