// Extract Stamp Image from PDF Page
//
// Demonstrates how to bind a PDF with PdfContentEditor, retrieve stamp annotations on a specific
// page, and save the stamp's image to a PNG file.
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
        const string imageOutputPath = "stamp_page2.png";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind the PDF to PdfContentEditor (no using – PdfContentEditor is not IDisposable)
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(pdfPath);

        // Retrieve all stamp annotations on page 2 (pages are 1‑based)
        StampInfo[] stamps = editor.GetStamps(2);

        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine("No stamps found on page 2.");
            return;
        }

        // Extract the image from the first stamp (or iterate if multiple are needed)
        foreach (StampInfo stamp in stamps)
        {
            if (stamp.Image != null)
            {
                // Save the extracted image to a file (PNG format)
                stamp.Image.Save(imageOutputPath, ImageFormat.Png);
                // Release GDI+ resources
                stamp.Image.Dispose();
                Console.WriteLine($"Stamp image saved to '{imageOutputPath}'.");
                break; // remove this if you want to save all stamp images
            }
        }
    }
}