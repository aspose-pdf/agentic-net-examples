// Add JPEG Image Stamp to Specific PDF Page
//
// Demonstrates loading a PDF, binding a JPEG image as a stamp, setting its size and rotation,
// applying it only to page 61, and saving the stamped PDF.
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
        const string imageJpeg = "stamp.jpg";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imageJpeg))
        {
            Console.Error.WriteLine($"Image not found: {imageJpeg}");
            return;
        }

        // Create a Facades Stamp and configure it
        var imageStamp = new Stamp();
        imageStamp.BindImage(imageJpeg);          // bind the JPEG image
        imageStamp.SetImageSize(100, 100);        // set size to 100x100 points
        imageStamp.Rotation = 0;                 // no rotation
        // Position – optional, defaults to (0,0). Adjust if needed.
        // imageStamp.SetOrigin(0, 0);
        imageStamp.Pages = new[] { 61 };         // apply only to page 61

        // Apply the stamp to the target PDF
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);
            pdfStamp.AddStamp(imageStamp);      // the only method that adds a stamp
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
