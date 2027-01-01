// Add GIF Image to Specific PDF Page using PdfFileMend
//
// Demonstrates binding an existing PDF with PdfFileMend, inserting a GIF image onto page 17 at
// given coordinates, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string gifImagePath  = "image.gif";

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(gifImagePath))
        {
            Console.Error.WriteLine($"GIF image not found: {gifImagePath}");
            return;
        }

        try
        {
            // PdfFileMend does NOT implement IDisposable; do NOT wrap in using
            PdfFileMend mend = new PdfFileMend();

            // Bind the existing PDF document
            mend.BindPdf(inputPdfPath);

            // Add the GIF image to page 17 at coordinates (200,200)
            // The AddImage overload expects an array of page numbers and a rectangle (llx, lly, urx, ury).
            // Here we place the image with its lower‑left corner at (200,200) and an arbitrary size
            // by setting the upper‑right corner at (400,400). Adjust the values as needed.
            int[] pages = new int[] { 17 };
            mend.AddImage(gifImagePath, pages, 200f, 200f, 400f, 400f);

            // Save the modified PDF
            mend.Save(outputPdfPath);

            Console.WriteLine($"Modified PDF saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
