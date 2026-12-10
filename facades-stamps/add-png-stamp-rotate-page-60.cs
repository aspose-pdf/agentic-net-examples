// Add PNG Stamp to a Specific PDF Page with Rotation
//
// Demonstrates how to load a PDF, bind a PNG image as a stamp, set its size, rotate it 270 degrees,
// apply it to page 60, and save the result using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string stampPng  = "stamp.png";
        const string outputPdf = "output.pdf";

        // Verify that source files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampPng))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPng}");
            return;
        }

        // Configure the stamp (Aspose.Pdf.Facades.Stamp)
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindImage(stampPng);                 // bind PNG image
        stamp.SetImageSize(150f, 150f);            // size 150x150 points
        stamp.Rotation = 270f;                    // rotate 270 degrees
        stamp.Pages = new[] { 60 };               // apply to page 60
        // Optional: set origin if you need a specific position
        // stamp.SetOrigin(0, 0);

        // Apply the stamp using PdfFileStamp
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);
            fileStamp.AddStamp(stamp);            // the only method to add a stamp
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
