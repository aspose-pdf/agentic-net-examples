// Convert PDF Pages to JPEG with Font Substitution and 300 DPI
//
// Demonstrates loading a PDF with PdfConverter, registering font substitutions, setting a 300 DPI
// resolution, and converting pages 1‑3 to JPEG images.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text; // required for FontRepository and SimpleFontSubstitution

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

        // PdfConverter implements IDisposable – wrap it in a using block.
        using (PdfConverter converter = new PdfConverter())
        {
            // Load the source PDF.
            converter.BindPdf(inputPdf);

            // Register font substitutions (original font name -> substitute font name).
            // FontRepository and SimpleFontSubstitution live in Aspose.Pdf.Text.
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times New Roman", "Helvetica"));
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", "Helvetica"));
            // Add more substitutions as needed.

            // Set the rendering resolution to 300 DPI.
            converter.Resolution = new Resolution(300);

            // Convert only pages 1 through 3.
            converter.StartPage = 1;
            converter.EndPage   = 3;

            // Perform the conversion.
            converter.DoConvert();

            // Save each converted page as a JPEG image.
            for (int pageNumber = 1; pageNumber <= 3; pageNumber++)
            {
                string outputPath = Path.Combine(outputDir, $"page{pageNumber}.jpg");
                // GetNextImage(string) infers the image format from the file extension.
                converter.GetNextImage(outputPath);
                Console.WriteLine($"Page {pageNumber} saved as {outputPath}");
            }
        }

        Console.WriteLine("Conversion completed.");
    }
}
