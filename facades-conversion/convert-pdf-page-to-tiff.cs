// Convert Specific PDF Page to TIFF using PdfConverter
//
// Shows how to load a PDF, bind it to PdfConverter, select page 4, and save that page as a TIFF
// image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTiff = "page4.tiff";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document (no FormPresentationMode property in current Aspose.Pdf versions)
        using (Document doc = new Document(inputPdf))
        {
            // Initialize the PdfConverter facade
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the loaded document to the converter
                converter.BindPdf(doc);

                // Specify the page range (only page 4)
                converter.StartPage = 4;
                converter.EndPage = 4;

                // Convert the specified page(s) to a TIFF image file
                converter.SaveAsTIFF(outputTiff);
            }
        }

        Console.WriteLine($"Page 4 saved as TIFF to '{outputTiff}'.");
    }
}
