// Rotate Image Stamp on Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, applying an image stamp rotated 210° to page 23,
// and saving the modified document.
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
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string stampImg = "stamp.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImg))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImg}");
            return;
        }

        // Bind the target PDF
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);

            // Configure a Facades stamp for the image
            var stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(stampImg);          // load the image
            stamp.Rotation = 210;               // rotate 210 degrees
            stamp.Pages = new[] { 23 };         // apply only to page 23
            // Optional: set the position of the stamp on the page
            // stamp.SetOrigin(0, 0); // bottom‑left corner (default is (0,0))

            // Add the stamp to the PDF and save
            pdfStamp.AddStamp(stamp);
            pdfStamp.Save(outputPdf);
        }
    }
}
