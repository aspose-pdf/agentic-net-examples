// Rotate Image Stamp on Specific PDF Page
//
// Shows how to load a PDF with PdfFileStamp, create an image stamp, rotate it 60 degrees, apply it
// only to page 22, and save the modified PDF.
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
        const string stampImage = "stamp.png";
        const string outputPdf  = "output.pdf";
        const int    pageNumber = 22;
        const float  rotation   = 60f; // degrees

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        // Bind the PDF file to the PdfFileStamp facade.
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);

            // Create a Facades stamp, bind the image, set rotation and page restriction.
            var stamp = new Stamp();
            stamp.BindImage(stampImage);
            stamp.Rotation = rotation;          // rotate 60 degrees
            stamp.IsBackground = false;        // place stamp in front of existing content
            stamp.Pages = new[] { pageNumber }; // apply only to page 22

            // Add the stamp to the PDF and save.
            fileStamp.AddStamp(stamp);
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPdf}'.");
    }
}
