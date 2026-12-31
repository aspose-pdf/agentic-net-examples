// Convert PDF Pages Starting from Page 5 to BMP Images
//
// Demonstrates loading a PDF, setting a start page, and converting the remaining pages to BMP
// images using the PdfConverter facade.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // Resolution lives here in recent versions

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "BmpPages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the document once to obtain the total page count
        Document pdfDoc = new Document(inputPdfPath);
        int totalPages = pdfDoc.Pages.Count;

        // PdfConverter is the Facade class used for page‑to‑image conversion
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF document
            converter.BindPdf(inputPdfPath);

            // Set the range: start from page 5 to the last page
            converter.StartPage = 5;
            converter.EndPage   = totalPages; // convert all remaining pages

            // Define resolution (default 96 DPI). Higher DPI yields larger images.
            converter.Resolution = new Resolution(300);

            // Prepare the conversion – this replaces the removed ConvertToImage method
            converter.DoConvert();

            // Track the current page number manually because PdfConverter no longer exposes CurrentPage
            int currentPage = converter.StartPage;

            // Iterate through the generated images. GetNextImage(string) saves the image directly to a file.
            while (converter.HasNextImage())
            {
                string outputPath = Path.Combine(outputFolder, $"Page_{currentPage}.bmp");
                // The overload expects a file path; the image is written directly to that path.
                converter.GetNextImage(outputPath);
                Console.WriteLine($"Saved page {currentPage} as BMP → {outputPath}");
                currentPage++;
            }

            // Release resources held by the converter
            converter.Close();
        }

        Console.WriteLine("Conversion completed.");
    }
}
