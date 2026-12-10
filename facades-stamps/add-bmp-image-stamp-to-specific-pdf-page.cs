// Add BMP Image Stamp to Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, binding a BMP image as a stamp, setting its size,
// applying it to page 47, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string bmpImage = "stamp.bmp";
        const string outputPdf = "output.pdf";

        // Verify that the source PDF and BMP image exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(bmpImage))
        {
            Console.Error.WriteLine($"BMP image not found: {bmpImage}");
            return;
        }

        try
        {
            // Create a Stamp object and configure the BMP image
            var imageStamp = new Aspose.Pdf.Facades.Stamp();
            imageStamp.BindImage(bmpImage);               // bind the BMP image
            imageStamp.SetImageSize(250, 100);            // set size to 250x100 points
            // Optional: set origin if a specific position is required
            // imageStamp.SetOrigin(0, 0);
            imageStamp.Pages = new[] { 47 };             // apply only to page 47
            imageStamp.IsBackground = false;             // place on top of existing content

            // Apply the stamp to the PDF using PdfFileStamp
            using (var pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPdf);               // load target PDF
                pdfStamp.AddStamp(imageStamp);            // add the configured stamp
                pdfStamp.Save(outputPdf);                 // save the result
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
