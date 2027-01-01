// Add JPG Image to a Specific PDF Page with PdfFileMend
//
// Demonstrates how to bind an existing PDF, insert a JPG image onto page 19 at given coordinates,
// and save the modified document using Aspose.Pdf.Facades.PdfFileMend.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string imageJpg  = "image.jpg";
        const string outputPdf = "output.pdf";
        const int    pageNum   = 19;
        const float  xPos      = 400f;
        const float  yPos      = 400f;
        // Define the size of the inserted image (you can adjust as needed).
        const float  imgWidth  = 200f;
        const float  imgHeight = 200f;

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imageJpg))
        {
            Console.Error.WriteLine($"Image file not found: {imageJpg}");
            return;
        }

        // PdfFileMend does not implement IDisposable, so no using block is required.
        PdfFileMend mend = new PdfFileMend();

        // Load (bind) the source PDF.
        mend.BindPdf(inputPdf);

        // Add the JPG image to page 19 at coordinates (400,400).
        // Use the overload that takes an int[] of page numbers and also requires width and height.
        mend.AddImage(imageJpg, new int[] { pageNum }, xPos, yPos, imgWidth, imgHeight);

        // Save the modified PDF.
        mend.Save(outputPdf);

        Console.WriteLine($"Image added and PDF saved to '{outputPdf}'.");
    }
}
