// Extract Stamp Image from PDF Page
//
// Shows how to bind a PDF with PdfContentEditor, retrieve stamps on the first page, extract the
// image from a stamp, and save it as a PNG file.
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
        const string outputImagePath = "stamp_image.png";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Bind the PDF to the content editor.
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(pdfPath);

        // Retrieve stamps on the first page (1‑based indexing).
        StampInfo[] stamps = editor.GetStamps(1);
        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine("No stamps found on page 1.");
            return;
        }

        // Extract the image from the first stamp.
        System.Drawing.Image stampImage = stamps[0].Image; // fully qualified to avoid ambiguity
        if (stampImage == null)
        {
            Console.WriteLine("The stamp does not contain an image.");
            return;
        }

        // Save the extracted image to a file.
        stampImage.Save(outputImagePath, ImageFormat.Png);
        Console.WriteLine($"Stamp image saved to '{outputImagePath}'.");

        // Dispose the image when done.
        stampImage.Dispose();
    }
}
