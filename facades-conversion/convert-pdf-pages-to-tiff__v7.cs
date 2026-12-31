// Convert PDF Pages to TIFF Images Using PdfConverter
//
// Shows how to load a PDF once, bind it to PdfConverter, set page range and resolution, and convert
// each page into a separate TIFF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // Resolution is still needed

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "TiffPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF once to obtain the total page count
            Document pdfDoc = new Document(inputPdf);
            int totalPages = pdfDoc.Pages.Count;

            // Convert each page individually using PdfConverter (cross‑platform API)
            for (int page = 1; page <= totalPages; page++)
            {
                // PdfConverter does not implement IDisposable, so we just instantiate it
                PdfConverter converter = new PdfConverter();

                // Bind the already‑loaded Document (avoids re‑reading the file)
                converter.BindPdf(pdfDoc);

                // Define the page range – a single page per iteration
                converter.StartPage = page;
                converter.EndPage   = page;

                // NOTE: In recent Aspose.Pdf versions the CoordinateType property is either removed
                // or its enum is no longer exposed. The conversion works correctly without setting it.
                // If a specific coordinate system is required, use TiffSettings with a TiffDevice
                // instead of PdfConverter.

                // Set the desired resolution (DPI). Adjust as needed.
                converter.Resolution = new Resolution(150);

                // Perform the conversion
                converter.DoConvert();

                // Save the result as a single‑page TIFF file
                string outPath = Path.Combine(outputDir, $"Page_{page}.tiff");
                converter.SaveAsTIFF(outPath);
                Console.WriteLine($"Saved page {page} as TIFF to '{outPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
