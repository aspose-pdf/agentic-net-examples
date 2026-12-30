// Convert PDF Pages to TIFF Images with PdfConverter
//
// Shows how to load a PDF, bind it to PdfConverter, set a 300 DPI resolution, and convert pages 1‑2
// into separate TIFF files.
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
        const string outputTiff1 = "page1.tiff";
        const string outputTiff2 = "page2.tiff";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdf))
        {
            // NOTE: Document.FormPresentationMode is not available in the current Aspose.Pdf version.
            // The requirement to set it to Production is therefore omitted.

            // Convert pages 1 and 2 to separate TIFF images using PdfConverter.
            for (int pageNumber = 1; pageNumber <= 2; pageNumber++)
            {
                // Create a fresh converter for each page to avoid state issues.
                using (PdfConverter converter = new PdfConverter())
                {
                    converter.BindPdf(doc);
                    converter.StartPage = pageNumber;
                    converter.EndPage   = pageNumber;
                    // Resolution expects a Resolution object, not an int.
                    converter.Resolution = new Resolution(300);
                    // Perform the conversion.
                    converter.DoConvert();
                    // Save the single‑page result as a TIFF file.
                    string outPath = pageNumber == 1 ? outputTiff1 : outputTiff2;
                    converter.SaveAsTIFF(outPath);
                }
            }
        }

        Console.WriteLine("Pages 1‑2 have been converted to TIFF images.");
    }
}
