// Add Image to Specific PDF Page
//
// Demonstrates loading a PDF, inserting an image onto page two at given coordinates using
// PdfFileMend, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string imagePath = "image.jpg";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // PdfFileMend does not implement IDisposable, so we instantiate it directly.
        PdfFileMend mend = new PdfFileMend();

        // Load the source PDF.
        mend.BindPdf(inputPdf);

        // Add the image to page 2.
        // The overload requires an array of page numbers and a rectangle (llx, lly, urx, ury).
        // Here we place the lower‑left corner at (100,150) and use an arbitrary size.
        mend.AddImage(imagePath, new int[] { 2 }, 100f, 150f, 500f, 650f);

        // Save the modified PDF.
        mend.Save(outputPdf);

        Console.WriteLine($"Image added and saved to '{outputPdf}'.");
    }
}
