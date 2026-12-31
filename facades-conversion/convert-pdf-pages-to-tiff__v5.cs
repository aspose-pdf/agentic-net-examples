// Convert PDF Pages to TIFF Images with PdfConverter
//
// Shows how to load a PDF, bind it to Aspose.Pdf.Facades.PdfConverter, set a resolution, and
// convert each page into a separate TIFF file named after the source PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // Added for Resolution

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Base name without extension, used for output file naming
        string baseName = Path.GetFileNameWithoutExtension(inputPdfPath);

        try
        {
            // Load the PDF document
            using (Document pdfDoc = new Document(inputPdfPath))
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the PDF document to the converter
                converter.BindPdf(pdfDoc);

                // Set a common resolution for all pages (e.g., 150 DPI)
                converter.Resolution = new Resolution(150);

                // Iterate using 1‑based page indexing (Aspose.Pdf rule)
                for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
                {
                    // Convert a single page
                    converter.StartPage = pageNumber;
                    converter.EndPage   = pageNumber;
                    converter.DoConvert();

                    // Build the output file name: <base>_page_<n>.tiff
                    string outputPath = $"{baseName}_page_{pageNumber}.tiff";

                    // Save the converted page as a TIFF image
                    converter.SaveAsTIFF(outputPath);

                    Console.WriteLine($"Saved page {pageNumber} as '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
