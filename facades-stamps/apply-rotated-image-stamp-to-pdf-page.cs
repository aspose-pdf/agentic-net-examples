// Apply Rotated Image Stamp to PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, binding an image as a stamp, rotating it 300
// degrees, applying it only to page 24, and saving the modified PDF.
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
        const string stampFile = "stamp.png"; // image or PDF page to use as stamp
        const string outputPdf = "output.pdf";

        // Verify files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampFile))
        {
            Console.Error.WriteLine($"Stamp file not found: {stampFile}");
            return;
        }

        // Create a Stamp and bind the image (or PDF) file.
        var stamp = new Stamp();
        // For an image use BindImage; for a PDF page use BindPdf(path, pageNumber).
        stamp.BindImage(stampFile);
        // Position the stamp at the lower‑left corner (origin).
        stamp.SetOrigin(0, 0);
        // Rotate the stamp 300 degrees.
        stamp.Rotation = 300;
        // Apply the stamp only to page 24 (1‑based index).
        stamp.Pages = new[] { 24 };
        // false = foreground (on top of page content).
        stamp.IsBackground = false;

        // Apply the stamp to the PDF.
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);
            pdfStamp.AddStamp(stamp);
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPdf}'.");
    }
}
