// Extract Stamp Image from PDF Page Using PdfContentEditor
//
// Demonstrates binding a PDF with PdfContentEditor, retrieving stamps on a specific page, and
// saving the stamp's image to a file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputImagePath = "stamp_page10.png";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // PdfContentEditor does NOT implement IDisposable; do NOT wrap in using
        PdfContentEditor editor = new PdfContentEditor();

        // Bind the PDF document to the editor
        editor.BindPdf(pdfPath);

        // Pages are 1‑based; retrieve stamps from page 10
        const int pageNumber = 10;
        StampInfo[] stamps = editor.GetStamps(pageNumber);

        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine($"No stamps found on page {pageNumber}.");
            return;
        }

        // Extract the image from the first stamp (adjust as needed)
        StampInfo stamp = stamps[0];
        Image stampImage = stamp.Image;

        if (stampImage == null)
        {
            Console.WriteLine("The stamp does not contain an image.");
            return;
        }

        // Save the extracted image to a file
        stampImage.Save(outputImagePath, ImageFormat.Png);
        stampImage.Dispose();

        Console.WriteLine($"Stamp image saved to '{outputImagePath}'.");
    }
}