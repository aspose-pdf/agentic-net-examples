// Using Pdffilestamp Load A Pdf Bind A Png Image Rotate The Stamp 45 Degrees On Page 3 And Save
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
        const string stampPng = "stamp.png";
        const string outputPdf = "output.pdf";

        // Verify source files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampPng))
        {
            Console.Error.WriteLine($"Image not found: {stampPng}");
            return;
        }

        // Configure the stamp (image, rotation, target page)
        var stamp = new Stamp();               // Aspose.Pdf.Facades.Stamp
        stamp.BindImage(stampPng);             // bind the PNG image
        stamp.Rotation = 45;                   // rotate 45 degrees
        stamp.Pages = new[] { 3 };             // apply only to page 3
        // Optionally set position with stamp.SetOrigin(x, y);

        // Apply the stamp to the PDF
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);       // load the target PDF
            pdfStamp.AddStamp(stamp);          // add the configured stamp
            pdfStamp.Save(outputPdf);          // save the result
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
