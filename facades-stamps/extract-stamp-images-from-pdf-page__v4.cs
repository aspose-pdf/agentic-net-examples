// Extract Stamp Images from a Specific PDF Page
//
// Demonstrates how to bind a PDF with PdfContentEditor, retrieve stamps on page 14, and save each
// stamp's image as a PNG file.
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
        const string inputPdfPath = "input.pdf";
        const string outputImageBasePath = "stamp_page14.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Bind the PDF document to PdfContentEditor (PdfContentEditor is not IDisposable)
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPdfPath);

        // Page numbers are 1‑based; retrieve stamps from page 14
        int pageNumber = 14;
        StampInfo[] stamps = editor.GetStamps(pageNumber);

        if (stamps == null || stamps.Length == 0)
        {
            Console.WriteLine($"No stamps found on page {pageNumber}.");
        }
        else
        {
            // Save each stamp image; differentiate filenames if more than one stamp exists
            for (int i = 0; i < stamps.Length; i++)
            {
                // Fully qualify the Image type to avoid ambiguity with Aspose.Pdf.Image
                System.Drawing.Image stampImage = stamps[i].Image; // System.Drawing.Image
                if (stampImage != null)
                {
                    string outputPath = i == 0
                        ? outputImageBasePath
                        : Path.GetFileNameWithoutExtension(outputImageBasePath) + $"_{i + 1}" + Path.GetExtension(outputImageBasePath);

                    // Save the image to a file (choose PNG format; adjust if needed)
                    stampImage.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Stamp image saved to '{outputPath}'.");
                }
            }
        }

        // Release resources held by the editor (optional; no Dispose method)
        editor.Close();
    }
}
