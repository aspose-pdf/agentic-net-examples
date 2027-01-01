// Add PNG Image to Specific PDF Page Using PdfFileMend
//
// Shows how to bind an existing PDF with PdfFileMend, insert a PNG image from a memory stream onto
// page 24 at given coordinates, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";      // source PDF
        const string outputPath = "output.pdf";  // destination PDF

        // Verify that the source PDF exists before trying to bind it.
        if (!File.Exists(pdfPath))
        {
            Console.WriteLine($"Source PDF not found: {Path.GetFullPath(pdfPath)}");
            return;
        }

        // A tiny 1x1 PNG encoded as Base64 – this removes the external file dependency.
        const string base64Png = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8DwHwAFBQIAX8jx0gAAAABJRU5ErkJggg==";
        byte[] pngBytes = Convert.FromBase64String(base64Png);

        using (MemoryStream imgStream = new MemoryStream(pngBytes))
        {
            // PdfFileMend does NOT implement IDisposable, so we instantiate it directly.
            PdfFileMend mend = new PdfFileMend();

            // Bind the existing PDF document.
            mend.BindPdf(pdfPath);

            // Add the PNG image to page 24 at coordinates (120,120).
            // Width and height are set to 200 points each – adjust as required.
            mend.AddImage(imgStream, new int[] { 24 }, 120f, 120f, 200f, 200f);

            // Save the modified PDF to the output file.
            mend.Save(outputPath);
        }

        Console.WriteLine($"Image added and PDF saved to '{outputPath}'.");
    }
}
