// Add Rotated PNG Stamp to Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, binding a PNG image as a stamp, setting its size,
// rotating it 45°, applying it to page 57, and saving the output.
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
        const string imagePng = "stamp.png";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imagePng))
        {
            Console.Error.WriteLine($"Image not found: {imagePng}");
            return;
        }

        // Configure the image stamp.
        var imageStamp = new Stamp();
        imageStamp.BindImage(imagePng);               // bind PNG image
        imageStamp.SetImageSize(300, 300);            // width & height in points
        imageStamp.Rotation = 45;                     // rotate 45 degrees
        imageStamp.IsBackground = false;             // place on top of page content
        imageStamp.Pages = new[] { 57 };              // apply only to page 57

        // Apply the stamp to the PDF.
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);
            pdfStamp.AddStamp(imageStamp);           // the only method that adds a stamp
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
