// Stamp TIFF Image on Specific PDF Page
//
// Demonstrates loading a PDF, binding a TIFF image as a stamp, applying it only to page 40, and
// saving the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string tiffImage  = "stamp.tif";
        const string outputPdf  = "output.pdf";
        const int    pageNumber = 40;

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(tiffImage))
        {
            Console.Error.WriteLine($"TIFF image not found: {tiffImage}");
            return;
        }

        try
        {
            // Create a Stamp object and configure it to use the TIFF image on the desired page.
            Stamp imageStamp = new Stamp();
            imageStamp.BindImage(tiffImage);          // bind the TIFF image as stamp content
            imageStamp.Pages = new[] { pageNumber }; // apply only to page 40
            // Optional: set position, opacity, etc.
            // imageStamp.SetOrigin(0, 0);
            // imageStamp.Opacity = 1.0f;

            // Apply the stamp to the PDF using PdfFileStamp.
            using (PdfFileStamp pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPdf);
                pdfStamp.AddStamp(imageStamp);
                pdfStamp.Save(outputPdf);
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
