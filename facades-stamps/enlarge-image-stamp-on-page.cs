// Enlarge Image Stamp on Specific PDF Page
//
// Shows how to load a PDF with PdfFileStamp, create an image stamp, enlarge its dimensions, apply
// it only to page 10, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string stampImagePath = "stamp.png";
        const string outputPdfPath  = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // PdfFileStamp implements IDisposable – use a using block
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            // Bind the source PDF
            pdfStamp.BindPdf(inputPdfPath);

            // Create a Facades Stamp, bind the image and enlarge it
            Stamp imgStamp = new Stamp();
            imgStamp.BindImage(stampImagePath);
            // Set explicit width and height (points). Adjust as needed.
            imgStamp.SetImageSize(300, 300); // enlarge to 300x300 points

            // Positioning – optional, defaults to bottom‑left. You can set XIndent/YIndent or alignment if needed.
            // imgStamp.XIndent = 100; // left offset
            // imgStamp.YIndent = 500; // bottom offset

            // Apply only to page 10 (1‑based index) and place in foreground
            imgStamp.Pages = new[] { 10 };
            imgStamp.IsBackground = false;

            // Add the stamp to the PDF
            pdfStamp.AddStamp(imgStamp);

            // Save the modified PDF
            pdfStamp.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPdfPath}'.");
    }
}
