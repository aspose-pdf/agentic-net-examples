// Add Rotated Background Image Stamp to a Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, creating an image stamp, rotating it 45°, setting
// it as a background, applying it to page 15, and saving the stamped document.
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

        // Verify required files exist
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

        // Bind the source PDF to the PdfFileStamp facade
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);

            // Create a stamp, bind the image, rotate, set background and target page
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(stampImg);
            stamp.Rotation = 45f;               // rotate 45 degrees
            stamp.IsBackground = true;          // place behind existing content
            stamp.Pages = new[] { 15 };          // apply only to page 15 (1‑based index)

            // Add the configured stamp to the document
            pdfStamp.AddStamp(stamp);

            // Save the stamped PDF
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
