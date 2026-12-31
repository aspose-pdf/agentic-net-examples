// Convert PDF Pages 1-4 to TIFF using PdfConverter
//
// Shows how to load a PDF, bind it to PdfConverter, set a page range and 120 DPI resolution, and
// convert the first four pages into a multi‑page TIFF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution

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

        // Ensure output folder exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPdf))
            {
                // Bind the document to PdfConverter
                using (PdfConverter converter = new PdfConverter())
                {
                    converter.BindPdf(doc);

                    // Set the page range (1‑4 or fewer if the document is shorter)
                    converter.StartPage = 1;
                    converter.EndPage   = Math.Min(4, doc.Pages.Count);

                    // Set rendering resolution (DPI)
                    converter.Resolution = new Resolution(120);

                    // Perform the conversion
                    converter.DoConvert();

                    // Save the selected pages as a multi‑page TIFF file
                    string outPath = Path.Combine(outputDir, "Pages_1_to_4.tiff");
                    converter.SaveAsTIFF(outPath);
                    Console.WriteLine($"Saved pages 1‑{converter.EndPage} as TIFF → {outPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
