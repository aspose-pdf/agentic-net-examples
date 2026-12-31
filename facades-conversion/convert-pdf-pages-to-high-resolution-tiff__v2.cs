// Convert PDF to High‑Quality PNG Images
//
// Demonstrates loading a PDF with PdfConverter, setting a 300 DPI resolution, and converting each
// page to a high‑quality PNG image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "Images";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable, so wrap it in a using block.
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the PDF file to the converter.
            converter.BindPdf(inputPdfPath);

            // Define the page range to convert.
            converter.StartPage = 1;
            converter.EndPage   = converter.PageCount; // total pages after binding

            // Set the desired resolution (DPI) for image conversion.
            converter.Resolution = new Resolution(300);

            // Prepare the conversion.
            converter.DoConvert();

            // Convert each page to a high‑quality PNG image.
            for (int page = 1; page <= converter.EndPage; page++)
            {
                string outputPath = Path.Combine(outputFolder, $"Page_{page}.png");
                // GetNextImage saves the next page; the format is inferred from the file extension.
                converter.GetNextImage(outputPath);
                Console.WriteLine($"Saved page {page} as PNG to '{outputPath}'.");
            }

            // Unbind the PDF when done (optional, as Dispose will handle it).
            converter.Close();
        }
    }
}
