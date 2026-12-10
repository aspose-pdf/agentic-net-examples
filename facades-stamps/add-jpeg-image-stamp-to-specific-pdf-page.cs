// Add JPEG Image Stamp to Specific PDF Page with Rotation
//
// Demonstrates loading a PDF with PdfFileStamp, binding a JPEG image as a stamp, rotating it 180°,
// placing it in the foreground on page 52, and saving the modified document.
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
        const string imageJpeg = "stamp.jpg";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imageJpeg))
        {
            Console.Error.WriteLine($"Image file not found: {imageJpeg}");
            return;
        }

        // Bind the source PDF to the PdfFileStamp facade.
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);

            // Configure the stamp (image, rotation, background flag, target pages).
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(imageJpeg);          // bind the JPEG image
            stamp.Rotation = 180;                // rotate 180 degrees
            stamp.IsBackground = false;          // place in foreground
            stamp.Pages = new[] { 52 };           // apply only to page 52
            // Optional: set origin if a specific position is required
            // stamp.SetOrigin(0, 0);

            // Apply the configured stamp to the document.
            fileStamp.AddStamp(stamp);
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
