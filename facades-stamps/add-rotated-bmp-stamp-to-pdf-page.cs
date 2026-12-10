// Add Rotated BMP Stamp to a Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, binding a BMP image as a stamp, rotating it 180
// degrees, applying it to page 5, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for the source PDF, BMP image stamp, and the output PDF
        const string pdfPath = "input.pdf";
        const string bmpPath = "stamp.bmp";
        const string outPath = "output.pdf";

        // Ensure the source files exist
        if (!System.IO.File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!System.IO.File.Exists(bmpPath))
        {
            Console.Error.WriteLine($"BMP not found: {bmpPath}");
            return;
        }

        // Use the Facades API – PdfFileStamp together with a fully‑qualified Stamp
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            // Bind the existing PDF document to the stamp object
            pdfStamp.BindPdf(pdfPath);

            // Create a Stamp, bind the BMP image and set required properties
            Aspose.Pdf.Facades.Stamp imgStamp = new Aspose.Pdf.Facades.Stamp();
            imgStamp.BindImage(bmpPath);
            imgStamp.Rotation = 180;               // rotate 180 degrees
            imgStamp.IsBackground = false;         // place on top of page content
            imgStamp.Pages = new[] { 5 };           // target page (1‑based)

            // Apply the stamp – AddStamp takes a single Stamp argument
            pdfStamp.AddStamp(imgStamp);

            // Save the modified PDF to the output file
            pdfStamp.Save(outPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outPath}'.");
    }
}
