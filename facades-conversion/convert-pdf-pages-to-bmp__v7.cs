// Convert PDF Pages to BMP Images with Range and Resolution
//
// Shows how to load a PDF with PdfConverter, set a page range (2‑8), define a 150 DPI resolution,
// and convert each selected page to separate BMP files.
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
        // Input PDF file
        const string inputPdf = "input.pdf";
        // Output folder for BMP images
        const string outputFolder = "BmpPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // PdfConverter implements IDisposable – wrap it in a using block
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF document
            converter.BindPdf(inputPdf);

            // Set the page range to convert (pages are 1‑based)
            converter.StartPage = 2;
            converter.EndPage   = 8;

            // Set the resolution (DPI) for the output images – requires a Resolution object
            converter.Resolution = new Resolution(150);

            // Perform the conversion; after this call images can be retrieved sequentially
            converter.DoConvert();

            // Loop through the selected pages and save each as a BMP image
            for (int page = converter.StartPage; page <= converter.EndPage; page++)
            {
                string outputPath = Path.Combine(outputFolder, $"page_{page}.bmp");
                // Save the current page; format is inferred from the file extension
                converter.GetNextImage(outputPath);
                Console.WriteLine($"Page {page} saved as {outputPath}");
            }

            // Release resources associated with the converter
            converter.Close();
        }

        Console.WriteLine("Conversion completed.");
    }
}
