// Extract Stamp Image from PDF Page
//
// Shows how to bind a PDF with PdfContentEditor, retrieve stamps on a given page, extract the
// stamp's image, and save it as a PNG file.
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
        const string inputPath = "input.pdf";
        const string outputImagePath = "stamp_page13.png";
        const int pageNumber = 13;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to PdfContentEditor
        using (PdfContentEditor editor = new PdfContentEditor())
        {
            editor.BindPdf(inputPath);

            // Retrieve all stamps on the specified page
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
            Console.WriteLine($"Stamp image saved to '{outputImagePath}'.");
        }
    }
}