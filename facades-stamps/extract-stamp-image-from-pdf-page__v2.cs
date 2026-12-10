// Extract Stamp Image from PDF Page
//
// Shows how to bind a PDF with PdfContentEditor, retrieve stamp annotations on a specific page, and
// save the stamp's image to an external file.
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
        const string outputImagePath = "stamp_page4.png";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // PdfContentEditor does NOT implement IDisposable; do NOT wrap in using
        PdfContentEditor editor = new PdfContentEditor();

        // Load the PDF document
        editor.BindPdf(pdfPath);

        // Retrieve all stamp annotations on page 4 (pages are 1‑based)
        StampInfo[] stamps = editor.GetStamps(4);

        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine("No stamps found on page 4.");
            return;
        }

        // Extract the image from the first stamp (adjust as needed for multiple stamps)
        StampInfo stamp = stamps[0];
        Image stampImage = stamp.Image;

        if (stampImage == null)
        {
            Console.WriteLine("Stamp does not contain an image.");
            return;
        }

        // Save the extracted image to a file (PNG format)
        using (stampImage)
        {
            stampImage.Save(outputImagePath, ImageFormat.Png);
        }

        Console.WriteLine($"Stamp image saved to '{outputImagePath}'.");
    }
}