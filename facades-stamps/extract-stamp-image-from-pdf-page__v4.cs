// Extract Stamp Image from PDF Page
//
// Shows how to bind a PDF to PdfContentEditor, retrieve stamp annotations on a given page, extract
// the image from a stamp, and save it as a PNG file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputImagePath = "stamp_page7_image.png";
        const int targetPage = 7;

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // PdfContentEditor does not implement IDisposable, so we instantiate it directly.
        PdfContentEditor editor = new PdfContentEditor();

        // Bind the PDF document to the editor.
        editor.BindPdf(pdfPath);

        // Retrieve all stamp annotations on the specified page.
        StampInfo[] stamps = editor.GetStamps(targetPage);
        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine($"No stamps found on page {targetPage}.");
            return;
        }

        // Extract the image from the first stamp (adjust index as needed).
        StampInfo stamp = stamps[0];
        // Fully qualify the Image type to avoid ambiguity with Aspose.Pdf.Image.
        System.Drawing.Image stampImage = stamp.Image; // System.Drawing.Image
        if (stampImage == null)
        {
            Console.WriteLine("The stamp does not contain an image.");
            return;
        }

        // Save the extracted image to a file (PNG format).
        stampImage.Save(outputImagePath, ImageFormat.Png);
        Console.WriteLine($"Stamp image saved to '{outputImagePath}'.");
    }
}
