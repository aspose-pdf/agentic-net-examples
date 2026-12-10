// Apply Rotated Image Stamp to a Specific PDF Page as Background
//
// Shows how to load a PDF with PdfFileStamp, bind a PNG image as a stamp, rotate it 90°, set it as
// a background, and apply it only to page 51 before saving the output.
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
        const string outputPdf = "output.pdf";
        const string imagePath = "stamp.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Configure the stamp (image, rotation, background, target pages)
        Stamp stamp = new Stamp();
        stamp.BindImage(imagePath);   // bind the PNG image
        stamp.Rotation = 90;          // rotate 90 degrees
        stamp.IsBackground = true;   // draw behind existing content
        stamp.Pages = new[] { 51 };   // apply only to page 51

        // Apply the stamp to the PDF
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);   // load source PDF
            pdfStamp.AddStamp(stamp);      // add the configured stamp
            pdfStamp.Save(outputPdf);      // save result
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
