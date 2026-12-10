// Extract Stamp Image from PDF Page
//
// Shows how to bind a PDF with PdfContentEditor, retrieve stamps on a specific page, and save the
// stamp's image as a PNG file.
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
        const string inputPdf = "input.pdf";
        const string outputImage = "stamp_page8.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Bind the PDF to a PdfContentEditor instance
            PdfContentEditor editor = new PdfContentEditor();
            editor.BindPdf(inputPdf);

            // Retrieve all stamps on page 8 (pages are 1‑based)
            StampInfo[] stamps = editor.GetStamps(8);

            if (stamps == null || stamps.Length == 0)
            {
                Console.WriteLine("No stamps found on page 8.");
                return;
            }

            // Extract the image from the first stamp (adjust as needed)
            StampInfo stamp = stamps[0];
            using (Image img = stamp.Image)
            {
                // Save the extracted image as PNG
                img.Save(outputImage, ImageFormat.Png);
            }

            Console.WriteLine($"Stamp image saved to '{outputImage}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}