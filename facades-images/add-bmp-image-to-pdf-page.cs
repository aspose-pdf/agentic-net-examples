// Add BMP Image to Specific PDF Page using PdfFileMend
//
// Demonstrates binding a PDF with PdfFileMend, inserting a BMP image onto page 16 at coordinates
// (50,50), and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string bmpImage = "image.bmp";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(bmpImage))
        {
            Console.Error.WriteLine($"BMP image not found: {bmpImage}");
            return;
        }

        // PdfFileMend does not implement IDisposable, so no using block is required.
        PdfFileMend mend = new PdfFileMend();

        // Bind the source PDF document using a Document instance (required for the overload).
        using (Document doc = new Document(inputPdf))
        {
            mend.BindPdf(doc);

            // Add the BMP image to page 16.
            // The AddImage overload expects an array of page numbers and a rectangle defined by
            // lower‑left (x1, y1) and upper‑right (x2, y2) coordinates.
            // Here we place the image with its lower‑left corner at (50, 50) and give it a
            // width/height of 100 points (adjust as needed).
            mend.AddImage(bmpImage, new int[] { 16 }, 50f, 50f, 150f, 150f);

            // Save the modified PDF.
            mend.Save(outputPdf);
        }

        Console.WriteLine($"Image added and saved to '{outputPdf}'.");
    }
}
